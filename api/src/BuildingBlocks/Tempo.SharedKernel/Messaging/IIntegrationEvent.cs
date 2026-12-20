namespace Tempo.SharedKernel.Messaging;

public interface IIntegrationEvent
{
    Guid? AccountId { get; }
}
