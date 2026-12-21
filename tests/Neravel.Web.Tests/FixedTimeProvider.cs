using System.Diagnostics.CodeAnalysis;

namespace Neravel.Web.Tests;

/// <summary>A clock stopped at one instant, in one local zone, whose timers never fire.</summary>
internal sealed class FixedTimeProvider(DateTimeOffset now, TimeZoneInfo localZone) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;

    public override TimeZoneInfo LocalTimeZone => localZone;

    public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period) => new StoppedTimer();

    [SuppressMessage("Performance", "CA1812", Justification = "Created by CreateTimer.")]
    private sealed class StoppedTimer : ITimer
    {
        public bool Change(TimeSpan dueTime, TimeSpan period) => true;

        public void Dispose()
        {
        }

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
}
