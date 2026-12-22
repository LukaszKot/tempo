using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using Tempo.Accounts.Domain.Aggregates;
using Tempo.Accounts.Infrastructure.Persistence;
using Tempo.Sessions.Domain.Aggregates;
using Tempo.Sessions.Infrastructure.Persistence;
using Tempo.Settings.Domain.Aggregates;
using Tempo.Settings.Infrastructure.Persistence;

using Thread = Tempo.Sessions.Domain.Aggregates.Thread;

namespace Tempo.IntegrationTests;

public class CrossAccountIsolationTests(AccountIsolationFixture fixture) : IClassFixture<AccountIsolationFixture>
{
    public static TheoryData<IsolationCase> Cases =>
    [
        new IsolationCase<AccountsDbContext, Account>("accounts", 1, a => a.Id, row => a => a.Id == row.Id),
        new IsolationCase<SettingsDbContext, AccountSettings>("settings", 1, s => s.Id, row => s => s.Id == row.Id),
        new IsolationCase<SessionsDbContext, Tag>("tags", 3, t => t.AccountId, row => t => t.Id == row.Id),
        new IsolationCase<SessionsDbContext, Thread>("threads", 1, t => t.AccountId, row => t => t.Id == row.Id),
    ];

    [Theory]
    [MemberData(nameof(Cases))]
    public async Task An_account_sees_only_its_own_rows(IsolationCase @case)
    {
        foreach (var account in new[] { fixture.Ada, fixture.Grace })
        {
            var rows = await fixture.AsAccountAsync(account, @case.RowsAsync);

            Assert.Equal(@case.RowsPerAccount, rows.Count);
            Assert.All(rows, row => Assert.Equal(account, @case.OwnerOf(row)));
        }
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public async Task An_account_cannot_find_another_accounts_rows_by_id(IsolationCase @case)
    {
        var gracesRows = await fixture.AsAccountAsync(fixture.Grace, @case.RowsAsync);

        foreach (var row in gracesRows)
        {
            Assert.False(await fixture.AsAccountAsync(fixture.Ada, services => @case.CanFindAsync(services, row)));
        }
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public async Task An_account_cannot_delete_another_accounts_rows(IsolationCase @case)
    {
        var gracesRows = await fixture.AsAccountAsync(fixture.Grace, @case.RowsAsync);

        foreach (var row in gracesRows)
        {
            Assert.Equal(0, await fixture.AsAccountAsync(fixture.Ada, services => @case.DeleteAsync(services, row)));
        }

        Assert.Equal(@case.RowsPerAccount, (await fixture.AsAccountAsync(fixture.Grace, @case.RowsAsync)).Count);
    }

    [Fact]
    public async Task Handling_AccountCreated_again_adds_no_more_defaults()
    {
        await fixture.HandleAccountCreatedAsync(fixture.Ada);

        Assert.Equal(
            (3, 1, 1),
            await fixture.AsAccountAsync(fixture.Ada, async services => (
                await services.GetRequiredService<SessionsDbContext>().Tags.CountAsync(TestContext.Current.CancellationToken),
                await services.GetRequiredService<SessionsDbContext>().Threads.CountAsync(TestContext.Current.CancellationToken),
                await services.GetRequiredService<SettingsDbContext>().Settings.CountAsync(TestContext.Current.CancellationToken))));
    }

    [Fact]
    public async Task A_query_without_an_account_throws() =>
        await Assert.ThrowsAnyAsync<InvalidOperationException>(() => fixture.AsAccountAsync(
            null,
            services => services.GetRequiredService<SessionsDbContext>().Tags.ToListAsync(TestContext.Current.CancellationToken)));
}
