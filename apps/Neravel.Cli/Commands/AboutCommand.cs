namespace Neravel.Cli.Commands;

/// <summary>Explains Neravel in plain words.</summary>
internal static class AboutCommand
{
    public const string Text = """
        Neravel is a calendar and a clock.

        The calendar
          A year has 26 months of 14 days, lettered A to Z (Aren to Zyra).
          1 January is always A01, and 15 January is always B01.
          26 x 14 = 364 days. The one or two days left over are threshold days:
          Z15 after month Z, and Z16 in a leap year. They belong to no month.
          Weekdays are the usual weekdays. A month is exactly two weeks,
          so every month of a year starts on the same weekday.
          Two months make a pair (A+B, C+D ... Y+Z): 28 days, four of each weekday.

        The clock
          A day has 100 Neravel hours (nh). An hour has 100 Neravel minutes (nmin).
          A minute has 100 ticks. So a day has 1,000,000 ticks.
          A time is the tick of the day as six digits: 500:000 is midday.
          The hour is the share of the day that has passed: 627:083 is 62.70%.

        In civil time
          1 nh   = 14 min 24 s
          1 nmin = 8.64 s
          1 tick = 86.4 ms

        Dates are written 2027-B01 (sortable) or 01B27 (for display).

        Try: neravel cal, neravel year, neravel convert 2027-01-15

        More about Neravel: http://neravel.com/
        This tool is an independent implementation, not affiliated with Neravel's authors.
        """;

    public static int Run(CliContext context)
    {
        // Written line by line so the output uses the writer's line endings, whatever the source file uses.
        foreach (string line in Text.Split('\n'))
        {
            context.Out.WriteLine(line.TrimEnd('\r'));
        }

        return 0;
    }
}
