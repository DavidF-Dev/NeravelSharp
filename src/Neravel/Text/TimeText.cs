using System.Numerics;

namespace Neravel.Text;

// Standard time formats. Each punctuates the six digits of the tick of the day.
internal static class TimeText
{
    public const int GeneralLength = 7;

    public static bool IsStandardFormat(char format) => format is 'G' or 'P' or 'h' or 'H' or 'R';

    public static int GetLength(char format) => format switch
    {
        'G' => GeneralLength,
        'P' => 6,
        'h' => 5,
        'H' => 8,
        _ => 6,
    };

    // The format must be one of the standard formats.
    public static void Write<TChar>(Span<TChar> destination, int tickOfDay, char format)
        where TChar : unmanaged, IBinaryInteger<TChar>
    {
        switch (format)
        {
            case 'G':
                TextHelpers.WriteDigits(destination, tickOfDay / 1000, 3);
                destination[3] = TextHelpers.Ascii<TChar>(':');
                TextHelpers.WriteDigits(destination[4..], tickOfDay % 1000, 3);
                break;
            case 'P':
                TextHelpers.WriteDigits(destination, tickOfDay / 10_000, 2);
                destination[2] = TextHelpers.Ascii<TChar>('.');
                TextHelpers.WriteDigits(destination[3..], tickOfDay / 100 % 100, 2);
                destination[5] = TextHelpers.Ascii<TChar>('%');
                break;
            case 'h':
                TextHelpers.WriteDigits(destination, tickOfDay / 10_000, 2);
                destination[2] = TextHelpers.Ascii<TChar>(':');
                TextHelpers.WriteDigits(destination[3..], tickOfDay / 100 % 100, 2);
                break;
            case 'H':
                TextHelpers.WriteDigits(destination, tickOfDay / 10_000, 2);
                destination[2] = TextHelpers.Ascii<TChar>(':');
                TextHelpers.WriteDigits(destination[3..], tickOfDay / 100 % 100, 2);
                destination[5] = TextHelpers.Ascii<TChar>(':');
                TextHelpers.WriteDigits(destination[6..], tickOfDay % 100, 2);
                break;
            default:
                TextHelpers.WriteDigits(destination, tickOfDay, 6);
                break;
        }
    }

    // The format must be one of the standard formats. Formats without ticks give the first tick of the minute.
    public static bool TryParse<TChar>(ReadOnlySpan<TChar> text, char format, out int tickOfDay)
        where TChar : unmanaged, IBinaryInteger<TChar>
    {
        tickOfDay = 0;
        if (text.Length != GetLength(format))
        {
            return false;
        }

        int high, middle, low;
        switch (format)
        {
            case 'G':
                if (!TextHelpers.IsAscii(text[3], ':')
                    || !TextHelpers.TryReadDigits(text[..3], out high)
                    || !TextHelpers.TryReadDigits(text[4..], out low))
                {
                    return false;
                }

                tickOfDay = (high * 1000) + low;
                return true;
            case 'P' or 'h':
                if (!TextHelpers.IsAscii(text[2], format == 'P' ? '.' : ':')
                    || (format == 'P' && !TextHelpers.IsAscii(text[5], '%'))
                    || !TextHelpers.TryReadDigits(text[..2], out high)
                    || !TextHelpers.TryReadDigits(text.Slice(3, 2), out middle))
                {
                    return false;
                }

                tickOfDay = (high * 10_000) + (middle * 100);
                return true;
            case 'H':
                if (!TextHelpers.IsAscii(text[2], ':')
                    || !TextHelpers.IsAscii(text[5], ':')
                    || !TextHelpers.TryReadDigits(text[..2], out high)
                    || !TextHelpers.TryReadDigits(text.Slice(3, 2), out middle)
                    || !TextHelpers.TryReadDigits(text[6..], out low))
                {
                    return false;
                }

                tickOfDay = (high * 10_000) + (middle * 100) + low;
                return true;
            default:
                return TextHelpers.TryReadDigits(text, out tickOfDay);
        }
    }
}
