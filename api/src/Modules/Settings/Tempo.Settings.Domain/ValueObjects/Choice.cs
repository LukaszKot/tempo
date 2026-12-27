using Tempo.SharedKernel.Results;

namespace Tempo.Settings.Domain.ValueObjects;

internal static class Choice
{
    public static Result<TChoice> Parse<TChoice>(string? name, TChoice current, Error unknown)
        where TChoice : struct, Enum
    {
        if (name is null)
        {
            return current;
        }

        foreach (var choice in Enum.GetValues<TChoice>())
        {
            if (string.Equals(choice.ToString(), name, StringComparison.OrdinalIgnoreCase))
            {
                return choice;
            }
        }

        return unknown;
    }
}
