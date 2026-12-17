using System.Text.RegularExpressions;

namespace Teas.Domain.Tests;

public class ErrorCodesTests
{
    // Backend-only codes the frozen frontend table does not list (money.out_of_range is thrown by Money.Of, SP3 P3).
    static readonly Dictionary<string, int> BackendOnly = new() { ["money.out_of_range"] = 422 };

    static string FrozenTs(string file = "platform.ts")
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d != null && !File.Exists(Path.Combine(d.FullName, "global.json"))) d = d.Parent;
        return File.ReadAllText(Path.Combine(d!.Parent!.FullName, "frontend", "src", "contract", file));
    }

    // the frozen block `export const <name> = { 'code': 422, ... } as const` as code -> statuses
    static Dictionary<string, int[]> FrozenBlock(string ts, string name)
    {
        var block = ts[ts.IndexOf("export const " + name, StringComparison.Ordinal)..];
        block = block[..block.IndexOf("} as const", StringComparison.Ordinal)];
        var frozen = new Dictionary<string, int[]>();
        foreach (Match m in Regex.Matches(block, @"'([a-z0-9_.]+)':\s*(\[[^\]]*\]|\d+)"))
            frozen[m.Groups[1].Value] = Regex.Matches(m.Groups[2].Value, @"\d+").Select(x => int.Parse(x.Value)).ToArray();
        return frozen;
    }

    [Fact]
    public void EveryCodeHasThaiAndEnglishTitles()
    {
        Assert.NotEmpty(ErrorCodes.All);
        foreach (var (code, e) in ErrorCodes.All)
        {
            Assert.False(string.IsNullOrWhiteSpace(e.Th), code + " th");
            Assert.False(string.IsNullOrWhiteSpace(e.En), code + " en");
            Assert.Matches("[฀-๿]", e.Th); // the Thai title is actually Thai
        }
    }

    [Fact]
    public void RegistryEqualsTheFrozenFrontendTablePlusTheBackendOnlyCodes()
    {
        var frozen = FrozenBlock(FrozenTs(), "ERROR_CODES");
        Assert.True(frozen.Count > 40, "parsed the frozen table: " + frozen.Count);

        var expected = frozen.ToDictionary(kv => kv.Key, kv => kv.Value);
        foreach (var (c, s) in BackendOnly) expected[c] = [s];
        // SP4.1: the ledger-owned codes are frozen in contract/ledger.ts; the registry holds the ones the backend throws so far (each with the frozen status)
        var ledger = FrozenBlock(FrozenTs("ledger.ts"), "LEDGER_ERROR_CODES");
        Assert.True(ledger.Count > 40, "parsed the frozen ledger table: " + ledger.Count);
        // SP4.2: the documents-owned codes are frozen in contract/documents.ts (DOCUMENTS_ERROR_CODES)
        var documents = FrozenBlock(FrozenTs("documents.ts"), "DOCUMENTS_ERROR_CODES");
        Assert.True(documents.Count > 80, "parsed the frozen documents table: " + documents.Count);
        foreach (var code in ErrorCodes.All.Keys.Where(k => !expected.ContainsKey(k)))
        {
            Assert.True(ledger.ContainsKey(code) || documents.ContainsKey(code), code + " is in none of platform.ts, LEDGER_ERROR_CODES, DOCUMENTS_ERROR_CODES");
            expected[code] = ledger.TryGetValue(code, out var l) ? l : documents[code];
        }
        Assert.Equal(expected.Keys.Order(), ErrorCodes.All.Keys.Order());
        foreach (var (code, statuses) in expected)
        {
            var e = ErrorCodes.All[code];
            Assert.Equal(statuses[0], e.Status);
            Assert.Equal(statuses.Length > 1 ? statuses[1] : (int?)null, e.AltStatus);
        }
    }

    [Fact]
    public void MoneyOutOfRangeIsARegisteredTeasExceptionMappedTo422()
    {
        var e = Assert.Throws<MoneyOutOfRangeException>(() => Money.Of(10000000000000000m));
        Assert.IsAssignableFrom<TeasException>(e);
        Assert.Equal(422, ErrorCodes.All[e.Code].Status);
    }

    [Fact]
    public void ATeasExceptionWithAnUnregisteredCodeIsRefused() =>
        Assert.Throws<ArgumentException>(() => new TeasException("nope.not_registered"));
}
