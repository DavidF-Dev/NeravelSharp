using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Neravel;

internal static class ThrowHelper
{
    public static void ThrowIfInvalid(NeravelMonth month, [CallerArgumentExpression(nameof(month))] string? paramName = null)
    {
        if ((uint)month > (uint)NeravelMonth.Z)
        {
            ThrowOutOfRange(paramName, month, "The month must be from A to Z.");
        }
    }

    public static void ThrowIfYearInvalid(int year, [CallerArgumentExpression(nameof(year))] string? paramName = null)
    {
        if (year is < 1 or > 9999)
        {
            ThrowOutOfRange(paramName, year, "The year must be from 1 to 9999.");
        }
    }

    [DoesNotReturn]
    public static void ThrowOutOfRange(string? paramName, object? actualValue, string message) =>
        throw new ArgumentOutOfRangeException(paramName, actualValue, message);

    [DoesNotReturn]
    public static void ThrowResultOutOfRange(string? paramName) =>
        throw new ArgumentOutOfRangeException(paramName, "The result is outside the supported range.");

    [DoesNotReturn]
    public static void ThrowNotComparable(string typeName, string paramName) =>
        throw new ArgumentException($"Object must be of type {typeName}.", paramName);
}
