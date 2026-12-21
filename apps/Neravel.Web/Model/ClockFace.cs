using System.Globalization;

namespace Neravel.Web.Model;

/// <summary>A Neravel time of day in the forms the clock shows.</summary>
public sealed record ClockFace
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    private ClockFace(NeravelTime time) => Time = time;

    /// <summary>The time shown.</summary>
    public NeravelTime Time { get; }

    /// <summary>"62:50": Neravel hours and minutes.</summary>
    public string HoursAndMinutes => Time.ToString("h", Invariant);

    /// <summary>":00": the tick within the minute, shown smaller after the hours and minutes.</summary>
    public string TickSuffix => ":" + Time.Tick.ToString("00", Invariant);

    /// <summary>"625:000": the standard form.</summary>
    public string Standard => Time.ToString("G", Invariant);

    /// <summary>"62.50%".</summary>
    public string PercentText => Time.ToString("P", Invariant);

    /// <summary>Share of the day passed, 0 to 100, for drawing a bar.</summary>
    public double PercentValue => (double)Time.Percent;

    /// <summary>"625 000": the tick of the day.</summary>
    public string TickOfDayText => CivilText.GroupDigits(Time.TickOfDay);

    /// <summary>"It is 62.50% of the way through the day, so it is hour 62."</summary>
    public string HourIdea => string.Create(
        Invariant, $"It is {PercentText} of the way through the day, so it is hour {Time.Hour}.");

    /// <summary>A sentence for screen readers: "Neravel time 62:50, 62.50% of the day."</summary>
    public string Summary => string.Create(Invariant, $"Neravel time {HoursAndMinutes}, {PercentText} of the day.");

    /// <summary>Describes <paramref name="time"/>.</summary>
    public static ClockFace For(NeravelTime time) => new(time);
}
