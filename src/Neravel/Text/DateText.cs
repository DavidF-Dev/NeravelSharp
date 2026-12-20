using System.Numerics;

namespace Neravel.Text;

// Standard date formats: sortable "yyyy-Mdd" and display "ddMyy".
internal static class DateText
{
    public const int SortableLength = 8;
    public const int DisplayLength = 5;

    public static void WriteSortable<TChar>(Span<TChar> destination, int year, NeravelMonth month, int day)
        where TChar : unmanaged, IBinaryInteger<TChar>
    {
        TextHelpers.WriteDigits(destination, year, 4);
        destination[4] = TextHelpers.Ascii<TChar>('-');
        destination[5] = TextHelpers.MonthLetter<TChar>(month);
        TextHelpers.WriteDigits(destination[6..], day, 2);
    }

    public static void WriteDisplay<TChar>(Span<TChar> destination, int year, NeravelMonth month, int day)
        where TChar : unmanaged, IBinaryInteger<TChar>
    {
        TextHelpers.WriteDigits(destination, day, 2);
        destination[2] = TextHelpers.MonthLetter<TChar>(month);
        TextHelpers.WriteDigits(destination[3..], year % 100, 2);
    }

    public static bool TryParseSortable<TChar>(ReadOnlySpan<TChar> text, out int dayNumber)
        where TChar : unmanaged, IBinaryInteger<TChar>
    {
        dayNumber = 0;
        return text.Length == SortableLength
            && TextHelpers.TryReadDigits(text[..4], out int year)
            && TextHelpers.IsAscii(text[4], '-')
            && TextHelpers.TryReadDigits(text[6..], out int day)
            && TryGetDayNumber(year, TextHelpers.ReadMonthLetter(text[5]), day, out dayNumber);
    }

    public static bool TryParseDisplay<TChar>(ReadOnlySpan<TChar> text, int twoDigitYearMax, out int dayNumber)
        where TChar : unmanaged, IBinaryInteger<TChar>
    {
        dayNumber = 0;
        return text.Length == DisplayLength
            && TextHelpers.TryReadDigits(text[..2], out int day)
            && TextHelpers.TryReadDigits(text[3..], out int shortYear)
            && TryGetDayNumber(ResolveTwoDigitYear(shortYear, twoDigitYearMax), TextHelpers.ReadMonthLetter(text[2]), day, out dayNumber);
    }

    // The year within the hundred years ending at twoDigitYearMax. May be out of range; the caller validates.
    public static int ResolveTwoDigitYear(int shortYear, int twoDigitYearMax) =>
        twoDigitYearMax - ((((twoDigitYearMax - shortYear) % 100) + 100) % 100);

    public static bool TryGetDayNumber(int year, int monthIndex, int day, out int dayNumber)
    {
        if (year is < 1 or > 9999
            || (uint)monthIndex >= NeravelDate.MonthsPerYear
            || day < 1
            || day > NeravelDate.MaxDay(year, (NeravelMonth)monthIndex))
        {
            dayNumber = 0;
            return false;
        }

        dayNumber = NeravelDate.YearStart(year) + (monthIndex * NeravelDate.DaysPerMonth) + day - 1;
        return true;
    }
}
