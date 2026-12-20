namespace Neravel.Text;

[Flags]
internal enum PatternFields
{
    Date = 1,
    Time = 2,
    DateTime = Date | Time,
}

// Custom patterns. A token is a run of one repeated ASCII letter; any other run of letters is
// invalid. Text in single quotes, a character after a backslash, and any other character are literal.
internal static class CustomPattern
{
    private const int Unset = -1;

    private enum TokenKind
    {
        End,
        Literal,
        Invalid,
        Year4,
        Year2,
        MonthLetter,
        MonthName,
        Day2,
        Day1,
        Hour,
        Minute,
        Tick,
    }

    /// <exception cref="FormatException">The pattern is not valid for <paramref name="fields"/>.</exception>
    public static bool TryFormat(
        ReadOnlySpan<char> format,
        PatternFields fields,
        string typeName,
        int year,
        NeravelMonth month,
        int day,
        int tickOfDay,
        Span<char> destination,
        out int charsWritten)
    {
        int index = 0;
        int position = 0;
        while (true)
        {
            TokenKind kind = NextToken(format, ref index, fields, out ReadOnlySpan<char> literal);
            if (kind == TokenKind.End)
            {
                break;
            }

            Span<char> rest = destination[position..];
            int length = kind switch
            {
                TokenKind.Literal => literal.Length,
                TokenKind.Year4 => 4,
                TokenKind.MonthLetter => 1,
                TokenKind.MonthName => NeravelMonthExtensions.GetSpokenNameUnchecked(month).Length,
                TokenKind.Day1 => day < 10 ? 1 : 2,
                TokenKind.Invalid => throw TextErrors.InvalidFormat(typeName),
                _ => 2,
            };

            if (rest.Length < length)
            {
                // Report an invalid pattern consistently, whatever the destination size.
                Validate(format, index, fields, typeName);
                charsWritten = 0;
                return false;
            }

            switch (kind)
            {
                case TokenKind.Literal:
                    literal.CopyTo(rest);
                    break;
                case TokenKind.Year4:
                    TextHelpers.WriteDigits(rest, year, 4);
                    break;
                case TokenKind.Year2:
                    TextHelpers.WriteDigits(rest, year % 100, 2);
                    break;
                case TokenKind.MonthLetter:
                    rest[0] = (char)('A' + (int)month);
                    break;
                case TokenKind.MonthName:
                    NeravelMonthExtensions.GetSpokenNameUnchecked(month).CopyTo(rest);
                    break;
                case TokenKind.Day2:
                case TokenKind.Day1:
                    TextHelpers.WriteDigits(rest, day, length);
                    break;
                case TokenKind.Hour:
                    TextHelpers.WriteDigits(rest, tickOfDay / 10_000, 2);
                    break;
                case TokenKind.Minute:
                    TextHelpers.WriteDigits(rest, tickOfDay / 100 % 100, 2);
                    break;
                default:
                    TextHelpers.WriteDigits(rest, tickOfDay % 100, 2);
                    break;
            }

            position += length;
        }

        charsWritten = position;
        return true;
    }

    // Missing time fields are zero. Date fields are always required when the pattern allows them.
    public static ParseStatus TryParse(
        ReadOnlySpan<char> text,
        ReadOnlySpan<char> format,
        PatternFields fields,
        int twoDigitYearMax,
        out int year,
        out int monthIndex,
        out int day,
        out int tickOfDay)
    {
        year = monthIndex = day = tickOfDay = 0;

        // Check the pattern first so that a bad pattern is reported whatever the text.
        ParseStatus status = Analyze(format, fields, twoDigitYearMax);
        if (status != ParseStatus.Success)
        {
            return status;
        }

        int year4 = Unset, year2 = Unset, month = Unset, dayValue = Unset, hour = Unset, minute = Unset, tick = Unset;
        int index = 0;
        int position = 0;
        while (true)
        {
            TokenKind kind = NextToken(format, ref index, fields, out ReadOnlySpan<char> literal);
            if (kind == TokenKind.End)
            {
                break;
            }

            ReadOnlySpan<char> rest = text[position..];
            int value;
            int length;
            bool ok;
            switch (kind)
            {
                case TokenKind.Literal:
                    position += literal.Length;
                    if (!rest.StartsWith(literal, StringComparison.Ordinal))
                    {
                        return ParseStatus.InvalidText;
                    }

                    continue;
                case TokenKind.Year4:
                    ok = TryReadFixed(rest, 4, out value) && Set(ref year4, value);
                    length = 4;
                    break;
                case TokenKind.Year2:
                    ok = TryReadFixed(rest, 2, out value) && Set(ref year2, value);
                    length = 2;
                    break;
                case TokenKind.MonthLetter:
                    value = rest.IsEmpty ? -1 : TextHelpers.ReadMonthLetter(rest[0]);
                    ok = value >= 0 && Set(ref month, value);
                    length = 1;
                    break;
                case TokenKind.MonthName:
                    value = ReadMonthName(rest, out length);
                    ok = value >= 0 && Set(ref month, value);
                    break;
                case TokenKind.Day2:
                    ok = TryReadFixed(rest, 2, out value) && Set(ref dayValue, value);
                    length = 2;
                    break;
                case TokenKind.Day1:
                    length = rest.Length >= 2 && char.IsAsciiDigit(rest[1]) ? 2 : 1;
                    ok = TryReadFixed(rest, length, out value) && Set(ref dayValue, value);
                    break;
                case TokenKind.Hour:
                    ok = TryReadFixed(rest, 2, out value) && Set(ref hour, value);
                    length = 2;
                    break;
                case TokenKind.Minute:
                    ok = TryReadFixed(rest, 2, out value) && Set(ref minute, value);
                    length = 2;
                    break;
                default:
                    ok = TryReadFixed(rest, 2, out value) && Set(ref tick, value);
                    length = 2;
                    break;
            }

            if (!ok)
            {
                return ParseStatus.InvalidText;
            }

            position += length;
        }

        if (position != text.Length)
        {
            return ParseStatus.InvalidText;
        }

        if ((fields & PatternFields.Date) != 0)
        {
            if (year4 != Unset)
            {
                if (year2 != Unset && year2 != year4 % 100)
                {
                    return ParseStatus.InvalidText;
                }

                year = year4;
            }
            else
            {
                year = DateText.ResolveTwoDigitYear(year2, twoDigitYearMax);
            }

            monthIndex = month;
            day = dayValue;
        }

        tickOfDay = (Math.Max(hour, 0) * 10_000) + (Math.Max(minute, 0) * 100) + Math.Max(tick, 0);
        return ParseStatus.Success;
    }

    private static ParseStatus Analyze(ReadOnlySpan<char> format, PatternFields fields, int twoDigitYearMax)
    {
        bool year4 = false, year2 = false, month = false, day = false;
        int index = 0;
        while (true)
        {
            switch (NextToken(format, ref index, fields, out _))
            {
                case TokenKind.End:
                    if ((fields & PatternFields.Date) == 0)
                    {
                        return ParseStatus.Success;
                    }

                    if (!(year4 || year2) || !month || !day)
                    {
                        return ParseStatus.InvalidFormat;
                    }

                    return !year4 && twoDigitYearMax == 0 ? ParseStatus.CenturyRequired : ParseStatus.Success;
                case TokenKind.Invalid:
                    return ParseStatus.InvalidFormat;
                case TokenKind.Year4:
                    year4 = true;
                    break;
                case TokenKind.Year2:
                    year2 = true;
                    break;
                case TokenKind.MonthLetter or TokenKind.MonthName:
                    month = true;
                    break;
                case TokenKind.Day1 or TokenKind.Day2:
                    day = true;
                    break;
            }
        }
    }

    private static void Validate(ReadOnlySpan<char> format, int index, PatternFields fields, string typeName)
    {
        TokenKind kind;
        while ((kind = NextToken(format, ref index, fields, out _)) != TokenKind.End)
        {
            if (kind == TokenKind.Invalid)
            {
                throw TextErrors.InvalidFormat(typeName);
            }
        }
    }

    private static TokenKind NextToken(ReadOnlySpan<char> format, ref int index, PatternFields fields, out ReadOnlySpan<char> literal)
    {
        literal = default;
        if (index >= format.Length)
        {
            return TokenKind.End;
        }

        char c = format[index];
        if (c == '\'')
        {
            int length = format[(index + 1)..].IndexOf('\'');
            if (length < 0)
            {
                return TokenKind.Invalid;
            }

            literal = format.Slice(index + 1, length);
            index += length + 2;
            return TokenKind.Literal;
        }

        if (c == '\\')
        {
            if (index + 1 >= format.Length)
            {
                return TokenKind.Invalid;
            }

            literal = format.Slice(index + 1, 1);
            index += 2;
            return TokenKind.Literal;
        }

        if (!char.IsAsciiLetter(c))
        {
            literal = format.Slice(index, 1);
            index++;
            return TokenKind.Literal;
        }

        int run = 1;
        while (index + run < format.Length && format[index + run] == c)
        {
            run++;
        }

        index += run;
        TokenKind kind = (c, run) switch
        {
            ('y', 4) => TokenKind.Year4,
            ('y', 2) => TokenKind.Year2,
            ('M', 1) => TokenKind.MonthLetter,
            ('M', 4) => TokenKind.MonthName,
            ('d', 2) => TokenKind.Day2,
            ('d', 1) => TokenKind.Day1,
            ('h', 2) => TokenKind.Hour,
            ('m', 2) => TokenKind.Minute,
            ('t', 2) => TokenKind.Tick,
            _ => TokenKind.Invalid,
        };

        PatternFields required = kind >= TokenKind.Hour ? PatternFields.Time : PatternFields.Date;
        return (fields & required) != 0 ? kind : TokenKind.Invalid;
    }

    private static bool TryReadFixed(ReadOnlySpan<char> text, int length, out int value)
    {
        value = 0;
        return text.Length >= length && TextHelpers.TryReadDigits(text[..length], out value);
    }

    private static int ReadMonthName(ReadOnlySpan<char> text, out int length)
    {
        // Each spoken name begins with its own month letter.
        length = 0;
        int index = text.IsEmpty ? -1 : TextHelpers.ReadMonthLetter(text[0]);
        if (index < 0)
        {
            return -1;
        }

        string name = NeravelMonthExtensions.GetSpokenNameUnchecked((NeravelMonth)index);
        if (!text.StartsWith(name, StringComparison.Ordinal))
        {
            return -1;
        }

        length = name.Length;
        return index;
    }

    private static bool Set(ref int field, int value)
    {
        if (field != Unset && field != value)
        {
            return false;
        }

        field = value;
        return true;
    }
}
