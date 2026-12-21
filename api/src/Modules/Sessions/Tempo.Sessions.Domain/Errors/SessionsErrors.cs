using Tempo.Sessions.Domain.ValueObjects;
using Tempo.SharedKernel.Results;

namespace Tempo.Sessions.Domain.Errors;

public static class SessionsErrors
{
    public static readonly Error EmptyTagId = new("sessions.tagId", "A tag id can't be empty.");

    public static readonly Error EmptyThreadId = new("sessions.threadId", "A thread id can't be empty.");

    public static readonly Error EmptyTagTitle = new("sessions.tagTitle", "A tag needs a title.");

    public static readonly Error InvalidTagColor = new("sessions.tagColor", "A tag colour is #RRGGBB.");

    public static readonly Error ThreadPositionOutOfRange = new(
        "sessions.threadPosition",
        $"A thread is number {ThreadPosition.Min} to {ThreadPosition.Max}.");
}
