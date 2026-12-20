using System.Buffers;
using System.Numerics;
using System.Text.Unicode;

namespace Neravel.Text;

internal static class TextHelpers
{
    private const int StackBufferLength = 256;

    // A custom token or literal never writes more than two characters per format character,
    // and no standard format writes more than 32.
    public static int MaxFormattedLength(int formatLength) => 32 + (2 * formatLength);

    public static TChar Ascii<TChar>(char c)
        where TChar : unmanaged, IBinaryInteger<TChar> => TChar.CreateTruncating(c);

    public static bool IsAscii<TChar>(TChar value, char c)
        where TChar : unmanaged, IBinaryInteger<TChar> => uint.CreateTruncating(value) == c;

    public static void WriteDigits<TChar>(Span<TChar> destination, int value, int count)
        where TChar : unmanaged, IBinaryInteger<TChar>
    {
        for (int i = count - 1; i >= 0; i--)
        {
            destination[i] = TChar.CreateTruncating('0' + (value % 10));
            value /= 10;
        }
    }

    public static void WriteDigits<TChar>(Span<TChar> destination, ulong value, int count)
        where TChar : unmanaged, IBinaryInteger<TChar>
    {
        for (int i = count - 1; i >= 0; i--)
        {
            destination[i] = TChar.CreateTruncating('0' + (int)(value % 10));
            value /= 10;
        }
    }

    public static int CountDigits(ulong value)
    {
        int count = 1;
        while (value >= 10)
        {
            value /= 10;
            count++;
        }

        return count;
    }

    public static bool TryReadDigits<TChar>(ReadOnlySpan<TChar> text, out int value)
        where TChar : unmanaged, IBinaryInteger<TChar>
    {
        value = 0;
        foreach (TChar c in text)
        {
            uint digit = uint.CreateTruncating(c) - '0';
            if (digit > 9)
            {
                return false;
            }

            value = (value * 10) + (int)digit;
        }

        return true;
    }

    public static bool IsDigit<TChar>(TChar c)
        where TChar : unmanaged, IBinaryInteger<TChar> => uint.CreateTruncating(c) - '0' <= 9;

    // Returns the month index for an upper-case letter A to Z, or -1.
    public static int ReadMonthLetter<TChar>(TChar c)
        where TChar : unmanaged, IBinaryInteger<TChar>
    {
        uint index = uint.CreateTruncating(c) - 'A';
        return index < NeravelDate.MonthsPerYear ? (int)index : -1;
    }

    public static TChar MonthLetter<TChar>(NeravelMonth month)
        where TChar : unmanaged, IBinaryInteger<TChar> => TChar.CreateTruncating('A' + (int)month);

    public static bool TryWriteAscii<TChar>(Span<TChar> destination, ReadOnlySpan<char> text)
        where TChar : unmanaged, IBinaryInteger<TChar>
    {
        if (destination.Length < text.Length)
        {
            return false;
        }

        for (int i = 0; i < text.Length; i++)
        {
            destination[i] = TChar.CreateTruncating(text[i]);
        }

        return true;
    }

    public static bool EqualsAscii<TChar>(ReadOnlySpan<TChar> text, ReadOnlySpan<char> expected)
        where TChar : unmanaged, IBinaryInteger<TChar>
    {
        if (text.Length != expected.Length)
        {
            return false;
        }

        for (int i = 0; i < text.Length; i++)
        {
            if (uint.CreateTruncating(text[i]) != expected[i])
            {
                return false;
            }
        }

        return true;
    }

    public static string ToString<T>(T value, ReadOnlySpan<char> format)
        where T : ISpanFormattable
    {
        int maxLength = MaxFormattedLength(format.Length);
        char[]? rented = null;
        Span<char> buffer = maxLength <= StackBufferLength
            ? stackalloc char[StackBufferLength]
            : (rented = ArrayPool<char>.Shared.Rent(maxLength));
        try
        {
            if (!value.TryFormat(buffer, out int written, format, null))
            {
                throw new InvalidOperationException("The formatted text exceeded its expected length.");
            }

            return new string(buffer[..written]);
        }
        finally
        {
            if (rented is not null)
            {
                ArrayPool<char>.Shared.Return(rented);
            }
        }
    }

    // Formats as UTF-16, then transcodes. Used for formats that may produce non-ASCII text.
    public static bool TryFormatUtf8<T>(T value, Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format)
        where T : ISpanFormattable
    {
        // Every UTF-16 character needs at least one UTF-8 byte, so text longer than the
        // destination in characters cannot fit; formatting into that many characters is enough.
        int maxLength = Math.Min(MaxFormattedLength(format.Length), utf8Destination.Length);
        char[]? rented = null;
        Span<char> buffer = maxLength <= StackBufferLength
            ? stackalloc char[StackBufferLength]
            : (rented = ArrayPool<char>.Shared.Rent(maxLength));
        try
        {
            if (!value.TryFormat(buffer[..maxLength], out int charsWritten, format, null)
                || Utf8.FromUtf16(buffer[..charsWritten], utf8Destination, out _, out bytesWritten) != OperationStatus.Done)
            {
                bytesWritten = 0;
                return false;
            }

            return true;
        }
        finally
        {
            if (rented is not null)
            {
                ArrayPool<char>.Shared.Return(rented);
            }
        }
    }
}
