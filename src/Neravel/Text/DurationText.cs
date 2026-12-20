using System.Numerics;

namespace Neravel.Text;

// Standard duration formats: a decimal number of a unit, then a suffix.
internal static class DurationText
{
    // The magnitude of long.MinValue.
    private const ulong MaxMagnitude = 1UL << 63;

    private const string SingularTick = " tick";

    public static bool IsStandardFormat(char format) => format is 'G' or 'm' or 't' or 'P';

    public static bool TryFormat<TChar>(Span<TChar> destination, out int written, long ticks, char format)
        where TChar : unmanaged, IBinaryInteger<TChar>
    {
        GetUnit(format, out int scale, out ReadOnlySpan<char> suffix);
        bool negative = ticks < 0;
        ulong magnitude = negative ? (ulong)(-(ticks + 1)) + 1 : (ulong)ticks;
        if (format == 't' && magnitude == 1)
        {
            suffix = SingularTick;
        }

        ulong unit = Pow10(scale);
        ulong whole = magnitude / unit;
        ulong fraction = magnitude % unit;

        // Shortest exact decimal: drop trailing zeros of the fraction.
        int fractionDigits = fraction == 0 ? 0 : scale;
        while (fractionDigits > 0 && fraction % 10 == 0)
        {
            fraction /= 10;
            fractionDigits--;
        }

        int wholeDigits = TextHelpers.CountDigits(whole);
        int length = (negative ? 1 : 0) + wholeDigits + (fractionDigits > 0 ? fractionDigits + 1 : 0) + suffix.Length;
        if (destination.Length < length)
        {
            written = 0;
            return false;
        }

        int position = 0;
        if (negative)
        {
            destination[position++] = TextHelpers.Ascii<TChar>('-');
        }

        TextHelpers.WriteDigits(destination[position..], whole, wholeDigits);
        position += wholeDigits;
        if (fractionDigits > 0)
        {
            destination[position++] = TextHelpers.Ascii<TChar>('.');
            TextHelpers.WriteDigits(destination[position..], fraction, fractionDigits);
            position += fractionDigits;
        }

        TextHelpers.TryWriteAscii(destination[position..], suffix);
        written = length;
        return true;
    }

    // Accepts an optional minus sign, whole digits, an optional fraction of up to the unit's
    // decimal places, and the unit's suffix.
    public static bool TryParse<TChar>(ReadOnlySpan<TChar> text, char format, out long ticks)
        where TChar : unmanaged, IBinaryInteger<TChar>
    {
        ticks = 0;
        GetUnit(format, out int scale, out ReadOnlySpan<char> suffix);
        int position = 0;
        bool negative = text.Length > 0 && TextHelpers.IsAscii(text[0], '-');
        if (negative)
        {
            position++;
        }

        int start = position;
        ulong whole = 0;
        while (position < text.Length && TextHelpers.IsDigit(text[position]))
        {
            if (whole > MaxMagnitude / 10)
            {
                return false;
            }

            whole = (whole * 10) + (uint.CreateTruncating(text[position]) - '0');
            position++;
        }

        if (position == start)
        {
            return false;
        }

        ulong fraction = 0;
        int fractionDigits = 0;
        if (scale > 0 && position < text.Length && TextHelpers.IsAscii(text[position], '.'))
        {
            position++;
            while (position < text.Length && TextHelpers.IsDigit(text[position]))
            {
                if (++fractionDigits > scale)
                {
                    return false;
                }

                fraction = (fraction * 10) + (uint.CreateTruncating(text[position]) - '0');
                position++;
            }

            if (fractionDigits == 0)
            {
                return false;
            }
        }

        if (format == 't' && whole == 1 && TextHelpers.EqualsAscii(text[position..], SingularTick))
        {
            suffix = SingularTick;
        }

        ulong unit = Pow10(scale);
        if (!TextHelpers.EqualsAscii(text[position..], suffix) || whole > MaxMagnitude / unit)
        {
            return false;
        }

        ulong magnitude = (whole * unit) + (fraction * Pow10(scale - fractionDigits));
        if (magnitude > (negative ? MaxMagnitude : MaxMagnitude - 1))
        {
            return false;
        }

        ticks = negative ? unchecked((long)(0 - magnitude)) : (long)magnitude;
        return true;
    }

    private static void GetUnit(char format, out int scale, out ReadOnlySpan<char> suffix)
    {
        switch (format)
        {
            case 'm':
                scale = 2;
                suffix = " nmin";
                break;
            case 't':
                scale = 0;
                suffix = " ticks";
                break;
            case 'P':
                scale = 4;
                suffix = "%";
                break;
            default:
                scale = 4;
                suffix = " nh";
                break;
        }
    }

    private static ulong Pow10(int exponent) => exponent switch
    {
        0 => 1,
        1 => 10,
        2 => 100,
        3 => 1000,
        _ => 10_000,
    };
}
