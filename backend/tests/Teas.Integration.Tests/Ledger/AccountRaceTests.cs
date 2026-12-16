using System.Net;
using Teas.App.Platform;
using Teas.Domain;
using Teas.Integration.Tests.Harness;

namespace Teas.Integration.Tests.Ledger;

// SP4.1 4.5 Concurrency: under any interleaving a used account never changes code / class / sub-class / postable, and a posting never lands on an account deactivated meanwhile.
public sealed partial class AccountsTests
{
    /// <summary>Starts a posting that inserts its lines and then waits, uncommitted (locks held), until released. Returns once the lines are in.</summary>
    async Task<(Task Posting, TaskCompletionSource Release)> HoldPostingAsync(Co c, string dr, string cr)
    {
        var inserted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var posting = Task.Run(() => PostAsync(c, dr, cr, 10000, async () => { inserted.SetResult(); await release.Task.WaitAsync(TimeSpan.FromSeconds(30)); }));
        await Task.WhenAny(inserted.Task, posting).WaitAsync(TimeSpan.FromSeconds(30));
        Assert.True(inserted.Task.IsCompleted, "the posting failed before inserting: " + (posting.IsFaulted ? posting.Exception?.GetBaseException().Message : ""));
        return (posting, release);
    }

    async Task<Co> TwoNewAccountsAsync()
    {
        var c = await NewAsync();
        Assert.Equal(HttpStatusCode.Created, (await Create(c, Acc("5190", "ค่าทดสอบ"))).Status);
        Assert.Equal(HttpStatusCode.Created, (await Create(c, Acc("4291", "รายได้ทดสอบ", "4000", "other-income", "other-income"))).Status);
        return c;
    }

    [Theory]
    [InlineData("code", "5195", "รหัส")]
    [InlineData("class", "other-expense", "หมวดบัญชี")]
    public async Task AFirstPostingInFlightFreezesTheAccountForAWriteWaitingOnItsRow(string field, string value, string frozen)
    {
        var c = await TwoNewAccountsAsync();
        Assert.False((await RowAsync(c, "5190")).GetProperty("inUse").GetBoolean());   // the first posting is the one in flight
        var (posting, release) = await HoldPostingAsync(c, "5190", "4291");
        var put = Put(c, "5190", new() { [field] = value });
        await Task.Delay(1000);
        Assert.False(put.IsCompleted, "the write must wait for the posting's lock");
        release.SetResult();
        await posting;
        var r = await put.WaitAsync(TimeSpan.FromSeconds(30));
        Assert.True((r.Status, r.Code) == (HttpStatusCode.UnprocessableEntity, "account.in_use") && Detail(r).StartsWith($"แก้{frozen}ของบัญชี 5190"), r.Raw);
        Assert.Equal("5190", (await RowAsync(c, "5190")).GetProperty("code").GetString());
    }

    [Fact]
    public async Task ADeactivateWaitingOnAnInFlightPostingSeesItsBalance()
    {
        var c = await TwoNewAccountsAsync();
        var (posting, release) = await HoldPostingAsync(c, "5190", "4291");
        var off = SetActive(c, "5190", false);
        await Task.Delay(1000);
        Assert.False(off.IsCompleted);
        release.SetResult();
        await posting;
        var r = await off.WaitAsync(TimeSpan.FromSeconds(30));
        Assert.True((r.Status, r.Code) == (HttpStatusCode.Conflict, "account.has_balance"), r.Raw);
        Assert.True((await RowAsync(c, "5190")).GetProperty("active").GetBoolean());
    }

    [Fact]
    public async Task APostingWaitingOnADeactivationInFlightIsRefusedAndLeavesNoLine()
    {
        var c = await TwoNewAccountsAsync();
        var row = await RowAsync(c, "5190");
        var id = Guid.Parse(row.GetProperty("id").GetString()!);
        var locked = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        // what the service does, held open: the row locked and switched off, uncommitted
        var deactivation = H.Db.AsAppAsync(new ScopeState(c.Company, c.User, false), async (conn, tx) =>
        {
            await using (var cmd = new Npgsql.NpgsqlCommand("UPDATE teas.accounts SET active = false, version = version + 1 WHERE company_id = @c AND id = @i", conn, tx))
            {
                cmd.Parameters.AddWithValue("c", c.Company); cmd.Parameters.AddWithValue("i", id);
                await cmd.ExecuteNonQueryAsync();
            }
            locked.SetResult();
            await release.Task.WaitAsync(TimeSpan.FromSeconds(30));
            return 0;
        }, commit: true);
        await locked.Task.WaitAsync(TimeSpan.FromSeconds(30));
        var posting = Task.Run(() => PostAsync(c, "5190", "4291"));
        await Task.Delay(1000);
        Assert.False(posting.IsCompleted, "the posting must wait for the deactivation's lock");
        release.SetResult();
        await deactivation;
        var e = await Assert.ThrowsAsync<TeasException>(() => posting.WaitAsync(TimeSpan.FromSeconds(30)));
        Assert.Equal("ledger.account_invalid", e.Code);
        Assert.Equal(0, await H.ScalarAsync<long>("SELECT count(*) FROM teas.journal_lines WHERE company_id = @c AND account_code = '5190'", P("c", c.Company)));
    }

    [Fact]
    public async Task ACreateUnderAParentBeingMadePostableWaitsAndThenGetsTheParentFieldError()
    {
        var c = await NewAsync();
        var locked = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        // header 5000 made postable, uncommitted (what a concurrent PUT does after its own freeze checks)
        var flip = H.Db.AsAppAsync(new ScopeState(c.Company, c.User, false), async (conn, tx) =>
        {
            await using (var cmd = new Npgsql.NpgsqlCommand("UPDATE teas.accounts SET postable = true WHERE company_id = @c AND code = '5000'", conn, tx))
            { cmd.Parameters.AddWithValue("c", c.Company); Assert.Equal(1, await cmd.ExecuteNonQueryAsync()); }
            locked.SetResult();
            await release.Task.WaitAsync(TimeSpan.FromSeconds(30));
            return 0;
        }, commit: true);
        await locked.Task.WaitAsync(TimeSpan.FromSeconds(30));
        var create = Create(c, Acc("5199", "ลูกใต้หมวด"));
        await Task.Delay(1000);
        if (create.IsCompleted) Assert.Fail("the create must wait for the parent lock; it answered " + (await create).Raw);
        release.SetResult();
        await flip;
        var r = await create.WaitAsync(TimeSpan.FromSeconds(30));
        Assert.True((r.Status, r.Code) == (HttpStatusCode.UnprocessableEntity, "record.invalid") && Field(r, "parent").StartsWith("ต้องเลือกบัญชีหมวด"), r.Raw);
    }
}
