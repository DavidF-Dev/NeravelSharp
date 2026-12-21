using System.Globalization;

namespace Neravel.Web.Model;

/// <summary>
/// Two-way converter between a civil date and a Neravel date. Holds the text of each field,
/// so a field the visitor is typing in is never overwritten, and a plain message for bad input.
/// </summary>
public sealed class DateConverter
{
    private const string CivilFormat = "yyyy-MM-dd";
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private int _year;

    /// <summary>Starts on <paramref name="initial"/>.</summary>
    public DateConverter(NeravelDate initial)
    {
        Result = initial;
        CivilText = string.Empty;
        YearText = string.Empty;
        ShowNeravel(initial);
        ShowCivil(initial);
    }

    /// <summary>The civil date as the native date picker expects it: "2027-01-15".</summary>
    public string CivilText { get; private set; }

    /// <summary>The Neravel year as typed.</summary>
    public string YearText { get; private set; }

    /// <summary>The Neravel month.</summary>
    public NeravelMonth Month { get; private set; }

    /// <summary>The Neravel day: 1 to 14, or 15 and 16 for threshold days.</summary>
    public int Day { get; private set; }

    /// <summary>The days the chosen month offers: 1 to 14, plus threshold days when the month is Z.</summary>
    public IReadOnlyList<int> DayOptions => Enumerable.Range(1, MaxDay(_year, Month)).ToArray();

    /// <summary>A plain message when the civil date cannot be read; otherwise null.</summary>
    public string? CivilError { get; private set; }

    /// <summary>A plain message when the Neravel year cannot be read; otherwise null.</summary>
    public string? YearError { get; private set; }

    /// <summary>The last valid date.</summary>
    public NeravelDate Result { get; private set; }

    /// <summary>The last valid date in all its forms.</summary>
    public DateDescription Description => DateDescription.For(Result);

    /// <summary>Reads a civil date from the date picker and updates the Neravel side.</summary>
    public void SetCivil(string? text)
    {
        CivilText = text ?? string.Empty;
        if (string.IsNullOrWhiteSpace(text))
        {
            CivilError = "Enter a date.";
            return;
        }

        if (!DateOnly.TryParseExact(text.Trim(), CivilFormat, Invariant, DateTimeStyles.None, out DateOnly civil))
        {
            CivilError = "Enter a date such as 2027-01-15.";
            return;
        }

        CivilError = null;
        Result = NeravelDate.FromDateOnly(civil);
        ShowNeravel(Result);
    }

    /// <summary>Reads the Neravel year and updates the civil side.</summary>
    public void SetYear(string? text)
    {
        YearText = text ?? string.Empty;
        if (!int.TryParse(YearText.Trim(), NumberStyles.None, Invariant, out int year) || year is < 1 or > 9999)
        {
            YearError = "Enter a year from 1 to 9999.";
            return;
        }

        YearError = null;
        _year = year;
        Day = Math.Min(Day, MaxDay(year, Month));
        Update();
    }

    /// <summary>Sets the Neravel month and updates the civil side. A day past the month's end moves to its last day.</summary>
    public void SetMonth(NeravelMonth month)
    {
        Month = month;
        Day = Math.Min(Day, MaxDay(_year, month));
        Update();
    }

    /// <summary>Sets the Neravel day and updates the civil side. A day the month lacks moves to its last day.</summary>
    public void SetDay(int day)
    {
        Day = Math.Clamp(day, 1, MaxDay(_year, Month));
        Update();
    }

    private static int MaxDay(int year, NeravelMonth month) =>
        month == NeravelMonth.Z ? 14 + NeravelDate.ThresholdDays(year) : 14;

    private void Update()
    {
        if (YearError is not null)
        {
            return;
        }

        Result = new NeravelDate(_year, Month, Day);
        CivilError = null;
        ShowCivil(Result);
    }

    private void ShowCivil(NeravelDate date) => CivilText = date.ToDateOnly().ToString(CivilFormat, Invariant);

    private void ShowNeravel(NeravelDate date)
    {
        _year = date.Year;
        YearText = date.Year.ToString(Invariant);
        YearError = null;
        Month = date.Month;
        Day = date.Day;
    }
}
