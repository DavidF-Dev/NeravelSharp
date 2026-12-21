namespace Neravel.Tests.Formatting;

public class AllocationTests
{
    [Fact]
    public void TryFormatAndTryParse_DoNotAllocate()
    {
        NeravelDate date = new(2027, NeravelMonth.B, 1);
        NeravelTime time = NeravelTime.FromTickOfDay(627_083);
        NeravelDateTime dateTime = new(date, time);
        NeravelDuration duration = NeravelDuration.FromTicks(-62_501);

        // The first pass runs each path once before measuring.
        Assert.True(Exercise(date, time, dateTime, duration));
        long before = GC.GetAllocatedBytesForCurrentThread();
        bool succeeded = Exercise(date, time, dateTime, duration);
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        Assert.True(succeeded);
        Assert.Equal(0, allocated);
    }

    private static bool Exercise(NeravelDate date, NeravelTime time, NeravelDateTime dateTime, NeravelDuration duration)
    {
        Span<char> chars = stackalloc char[64];
        Span<byte> bytes = stackalloc byte[64];
        bool ok = true;
        for (int i = 0; i < 100; i++)
        {
            ok &= date.TryFormat(chars, out int written, "G");
            ok &= NeravelDate.TryParse(chars[..written], out _);
            ok &= date.TryFormat(bytes, out written, "L");
            ok &= date.TryFormat(chars, out written, "d MMMM yyyy");
            ok &= NeravelDate.TryParseExact(chars[..written], "d MMMM yyyy", out _);
            ok &= date.TryFormat(bytes, out written);
            ok &= NeravelDate.TryParse(bytes[..written], out _);

            ok &= time.TryFormat(chars, out written, "P");
            ok &= NeravelTime.TryParseExact(chars[..written], "P", out _);
            ok &= time.TryFormat(bytes, out written, "hh:mm:tt");
            ok &= time.TryFormat(bytes, out written);
            ok &= NeravelTime.TryParse(bytes[..written], out _);

            ok &= dateTime.TryFormat(chars, out written);
            ok &= NeravelDateTime.TryParse(chars[..written], out _);
            ok &= dateTime.TryFormat(chars, out written, "d");
            ok &= NeravelDateTime.TryParseExact(chars[..written], "d", 2049, out _);

            ok &= duration.TryFormat(chars, out written);
            ok &= NeravelDuration.TryParse(chars[..written], out _);
            ok &= duration.TryFormat(chars, out written, "m");
            ok &= NeravelDuration.TryParseExact(chars[..written], "m", out _);

            ok &= NeravelMonth.TryParseName("bernal", out _);
            ok &= NeravelMonth.TryParseName("q".AsSpan(), out _);
            ok &= NeravelTime.FromPercent(time.Percent) == time;
            ok &= NeravelDate.WeekdaysInMonth(2027, NeravelMonth.B, DayOfWeek.Monday).First.Day == 4;
        }

        return ok;
    }
}
