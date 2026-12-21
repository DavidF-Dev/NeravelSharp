namespace Neravel.Web.Model;

/// <summary>One day in the calendar grid or the threshold strip.</summary>
/// <param name="Date">The Neravel date.</param>
/// <param name="IsToday">Whether it is today in the chosen time zone.</param>
public sealed record CalendarCell(NeravelDate Date, bool IsToday)
{
    /// <summary>"01".</summary>
    public string DayText => Description.DayText;

    /// <summary>"15 Jan".</summary>
    public string CivilText => Model.CivilText.ShortDate(Date.ToDateOnly());

    /// <summary>"Z15": the letter and day, for threshold days.</summary>
    public string Code => Description.MonthLetter + Description.DayText;

    /// <summary>Saturday or Sunday.</summary>
    public bool IsWeekend => Date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;

    /// <summary>All the forms of the date.</summary>
    public DateDescription Description { get; } = DateDescription.For(Date);
}

/// <summary>One Neravel month laid out as two rows of seven days, plus the threshold days after Z.</summary>
public sealed class CalendarMonthView
{
    private CalendarMonthView(int year, NeravelMonth month, NeravelDate today)
    {
        Year = year;
        Month = month;
        var first = new NeravelDate(year, month, 1);
        var last = new NeravelDate(year, month, 14);

        Title = MonthText.Label(month);
        CivilRange = Model.CivilText.Range(first.ToDateOnly(), last.ToDateOnly());
        PairLabel = PairText.WithPartner(year, month);

        WeekdayHeadings = Enumerable.Range(0, 7)
            .Select(i => Model.CivilText.ShortWeekday(first.AddDays(i).DayOfWeek))
            .ToArray();

        Rows = Enumerable.Range(0, 2)
            .Select(row => (IReadOnlyList<CalendarCell>)Enumerable.Range(1, 7)
                .Select(column => Cell(new NeravelDate(year, month, (row * 7) + column), today))
                .ToArray())
            .ToArray();

        ThresholdDays = month == NeravelMonth.Z
            ? Enumerable.Range(15, NeravelDate.ThresholdDays(year))
                .Select(day => Cell(new NeravelDate(year, NeravelMonth.Z, day), today))
                .ToArray()
            : [];
    }

    /// <summary>The year shown.</summary>
    public int Year { get; }

    /// <summary>The month shown.</summary>
    public NeravelMonth Month { get; }

    /// <summary>"B · Bernal".</summary>
    public string Title { get; }

    /// <summary>"15 – 28 January 2027".</summary>
    public string CivilRange { get; }

    /// <summary>"Pair 1 with A · Aren".</summary>
    public string PairLabel { get; }

    /// <summary>Short weekday names, starting from the weekday of day 1.</summary>
    public IReadOnlyList<string> WeekdayHeadings { get; }

    /// <summary>Two rows of seven days. Each column is one weekday.</summary>
    public IReadOnlyList<IReadOnlyList<CalendarCell>> Rows { get; }

    /// <summary>Z15 and, in a leap year, Z16. Empty unless the month is Z.</summary>
    public IReadOnlyList<CalendarCell> ThresholdDays { get; }

    /// <summary>Whether a month comes before this one in the supported range.</summary>
    public bool HasPrevious => Year > 1 || Month != NeravelMonth.A;

    /// <summary>Whether a month comes after this one in the supported range.</summary>
    public bool HasNext => Year < 9999 || Month != NeravelMonth.Z;

    /// <summary>The month before, across years.</summary>
    public (int Year, NeravelMonth Month) Previous =>
        Month == NeravelMonth.A ? (Year - 1, NeravelMonth.Z) : (Year, Month - 1);

    /// <summary>The month after, across years.</summary>
    public (int Year, NeravelMonth Month) Next =>
        Month == NeravelMonth.Z ? (Year + 1, NeravelMonth.A) : (Year, Month + 1);

    /// <summary>Lays out <paramref name="month"/> of <paramref name="year"/>, marking <paramref name="today"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The year is outside 1 to 9999.</exception>
    public static CalendarMonthView Create(int year, NeravelMonth month, NeravelDate today) => new(year, month, today);

    private static CalendarCell Cell(NeravelDate date, NeravelDate today) => new(date, date == today);
}
