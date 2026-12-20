namespace Tempo.Messaging.Dispatch;

public enum DispatchOutcome
{
    Completed,
    Abandoned,
    DeadLettered,
}
