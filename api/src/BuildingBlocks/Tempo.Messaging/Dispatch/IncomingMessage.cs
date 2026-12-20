namespace Tempo.Messaging.Dispatch;

public sealed record IncomingMessage(string MessageId, string Type, string? AccountId, string Payload);
