using System.Data.Common;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

using Tempo.Messaging.Outbox;
using Tempo.Messaging.Tests.TestModule;

namespace Tempo.IntegrationTests;

public class OutboxTransactionTests(SqlServerFixture sqlServer) : IClassFixture<SqlServerFixture>
{
    private static readonly DateTimeOffset Now = new(2026, 12, 20, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task The_change_and_its_outbox_message_commit_together()
    {
        await using var services = await MessagingDatabase.CreateAsync(sqlServer);

        var widget = await services.SaveWidgetAsync(Guid.NewGuid(), Now);

        Assert.Equal(widget.Id, Assert.Single(await services.QueryAsync(c => c.Widgets.ToListAsync())).Id);
        Assert.Single(await services.QueryAsync(c => c.Set<OutboxMessage>().ToListAsync()));
    }

    [Fact]
    public async Task A_failed_commit_saves_neither_the_change_nor_its_outbox_message()
    {
        var failingCommit = new FailingCommitInterceptor();
        await using var services = await MessagingDatabase.CreateAsync(
            sqlServer,
            options => options.AddInterceptors(failingCommit));
        failingCommit.Armed = true;

        await Assert.ThrowsAnyAsync<Exception>(() => services.SaveWidgetAsync(Guid.NewGuid(), Now));

        Assert.Empty(await services.QueryAsync(c => c.Widgets.ToListAsync()));
        Assert.Empty(await services.QueryAsync(c => c.Set<OutboxMessage>().ToListAsync()));
    }

    private sealed class FailingCommitInterceptor : DbTransactionInterceptor
    {
        public bool Armed { get; set; }

        public override ValueTask<InterceptionResult> TransactionCommittingAsync(
            DbTransaction transaction,
            TransactionEventData eventData,
            InterceptionResult result,
            CancellationToken cancellationToken = default) =>
            Armed
                ? throw new InvalidOperationException("The commit failed.")
                : base.TransactionCommittingAsync(transaction, eventData, result, cancellationToken);
    }
}
