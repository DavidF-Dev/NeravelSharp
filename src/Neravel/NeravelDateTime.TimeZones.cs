namespace Neravel;

public readonly partial struct NeravelDateTime
{
    /// <summary>Gets the local wall-clock reading of an instant in a time zone. Floors to the tick.</summary>
    /// <exception cref="ArgumentNullException"><paramref name="zone"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The local reading is outside the supported range.</exception>
    public static NeravelDateTime FromInstant(DateTimeOffset instant, TimeZoneInfo zone)
    {
        ArgumentNullException.ThrowIfNull(zone);

        // TimeZoneInfo.ConvertTime clamps to DateTime's range, so compute the local ticks directly.
        long local = instant.UtcTicks + zone.GetUtcOffset(instant).Ticks;
        if ((ulong)local > (ulong)DateTime.MaxValue.Ticks)
        {
            ThrowHelper.ThrowResultOutOfRange(nameof(instant));
        }

        return new NeravelDateTime(local / NeravelDuration.BclTicksPerTick);
    }

    /// <summary>
    /// Resolves this local reading to an instant in a time zone, at the start of the tick.
    /// The result carries the zone's offset at that instant.
    /// </summary>
    /// <param name="zone">The time zone of the reading.</param>
    /// <param name="ambiguous">How to resolve a reading that occurs twice because the clocks went back.</param>
    /// <param name="skipped">How to resolve a reading that never occurs because the clocks went forward.</param>
    /// <exception cref="ArgumentNullException"><paramref name="zone"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">An option is not defined, or the instant is outside the range of <see cref="DateTimeOffset"/>.</exception>
    /// <exception cref="LocalTimeResolutionException">The reading is skipped or repeated and the matching option is <c>Throw</c>.</exception>
    public DateTimeOffset ToInstant(
        TimeZoneInfo zone,
        AmbiguousTimeResolution ambiguous = AmbiguousTimeResolution.Earlier,
        SkippedTimeResolution skipped = SkippedTimeResolution.ShiftForward)
    {
        ArgumentNullException.ThrowIfNull(zone);
        if ((uint)ambiguous > (uint)AmbiguousTimeResolution.Throw)
        {
            ThrowHelper.ThrowOutOfRange(nameof(ambiguous), ambiguous, "The value is not a defined AmbiguousTimeResolution.");
        }

        if ((uint)skipped > (uint)SkippedTimeResolution.Throw)
        {
            ThrowHelper.ThrowOutOfRange(nameof(skipped), skipped, "The value is not a defined SkippedTimeResolution.");
        }

        DateTime local = ToDateTime();

        if (zone.IsInvalidTime(local))
        {
            if (skipped == SkippedTimeResolution.Throw)
            {
                throw new LocalTimeResolutionException(this, zone, isSkippedTime: true);
            }

            var beforeGap = new DateTimeOffset(local, OffsetBeforeGap(zone, local));
            return TimeZoneInfo.ConvertTime(beforeGap, zone);
        }

        if (zone.IsAmbiguousTime(local))
        {
            if (ambiguous == AmbiguousTimeResolution.Throw)
            {
                throw new LocalTimeResolutionException(this, zone, isSkippedTime: false);
            }

            TimeSpan[] offsets = zone.GetAmbiguousTimeOffsets(local);
            TimeSpan earlier = offsets[0];
            TimeSpan later = offsets[0];
            foreach (TimeSpan offset in offsets)
            {
                // A larger offset puts the same reading at an earlier instant.
                earlier = offset > earlier ? offset : earlier;
                later = offset < later ? offset : later;
            }

            return new DateTimeOffset(local, ambiguous == AmbiguousTimeResolution.Earlier ? earlier : later);
        }

        return new DateTimeOffset(local, zone.GetUtcOffset(local));
    }

    private static TimeSpan OffsetBeforeGap(TimeZoneInfo zone, DateTime local)
    {
        // Offsets lie within a day of UTC, so this instant precedes the transition that made the gap.
        long probeTicks = Math.Max(local.Ticks - TimeSpan.TicksPerDay, 0);
        return zone.GetUtcOffset(new DateTime(probeTicks, DateTimeKind.Utc));
    }
}
