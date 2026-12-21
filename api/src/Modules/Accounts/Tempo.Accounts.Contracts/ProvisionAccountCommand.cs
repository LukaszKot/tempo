using Mediator;

namespace Tempo.Accounts.Contracts;

public sealed record ProvisionAccountCommand(string? Email, string? DisplayName) : ICommand;
