using System.Text.RegularExpressions;

namespace Teas.Domain.Tests.Ledger;

// SP4.1 L2 BLIND acceptance (L-I30 and the L2 architecture rules, spec 4.3 / L2 "Rules"): source scans only, no reference to any L2 type.
// Written from the spec alone. Allow-list per spec L2: "Placement.AtDate appears only in the allow-listed caller namespaces of 4.3
// (in SP4.1: the kernel itself and the test endpoint; SP4.8 / SP4.11 add theirs)". The kernel is LedgerKernel (+ PeriodGate, 4.1).
public sealed class L2AcceptanceTests
{
    static readonly string[] KernelFiles = ["LedgerKernel.cs", "PeriodGate.cs"];   // ADAPT: spec does not pin which files "the kernel itself" is; 4.1 names LedgerKernel (+ PeriodGate)

    static string SrcRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "backend", "src"))) dir = dir.Parent;
        return dir is null ? throw new InvalidOperationException("backend/src not found above the test binaries") : Path.Combine(dir.FullName, "backend", "src");
    }

    static IEnumerable<(string name, string path, string text)> Sources() =>
        Directory.EnumerateFiles(SrcRoot(), "*.cs", SearchOption.AllDirectories)
            .Where(p => !p.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}") && !p.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}"))
            .Select(p => (Path.GetFileName(p), p, File.ReadAllText(p)));

    // L-I30: "placement = at_date comes only from the three allow-listed callers" (SP4.1: the kernel itself)
    [Fact]
    public void L_I30_PlacementAtDateIsNamedOnlyInTheKernel()
    {
        var offenders = Sources().Where(s => Regex.IsMatch(s.text, @"\bPlacement\s*\.\s*AtDate\b") && !KernelFiles.Contains(s.name)).Select(s => s.path).ToList();
        Assert.True(offenders.Count == 0, "Placement.AtDate outside the allow-listed callers:\n" + string.Join("\n", offenders));
        Assert.Contains(Sources(), s => s.name == "LedgerKernel.cs");   // the kernel exists where the spec says
    }

    // L2 Rules: "only LedgerKernel inserts into journal_*"
    [Fact]
    public void L2_OnlyTheKernelInsertsIntoTheJournalTables()
    {
        var sql = new Regex(@"INSERT\s+INTO\s+(teas\.)?journal_(entries|lines)", RegexOptions.IgnoreCase);
        var ef = new Regex(@"\bJournal(Entries|Lines)\s*\.\s*(Add|AddRange|AddAsync|AddRangeAsync)\b");
        var offenders = Sources().Where(s => (sql.IsMatch(s.text) || ef.IsMatch(s.text)) && !KernelFiles.Contains(s.name)).Select(s => s.path).ToList();
        Assert.True(offenders.Count == 0, "journal_* written outside the kernel:\n" + string.Join("\n", offenders));
    }

    // L2 Rules: "only LedgerKernel calls PostingResolver.Resolve"
    [Fact]
    public void L2_OnlyTheKernelCallsPostingResolverResolve()
    {
        var call = new Regex(@"\.\s*Resolve\s*\(");
        var offenders = Sources()
            .Where(s => s.text.Contains("PostingResolver") && call.IsMatch(s.text) && !KernelFiles.Contains(s.name) && s.name != "PostingResolver.cs")
            .Select(s => s.path).ToList();
        Assert.True(offenders.Count == 0, "PostingResolver.Resolve called outside the kernel:\n" + string.Join("\n", offenders));
    }
}
