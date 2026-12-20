namespace Neravel.Tests.TimeZones;

public class LocalTimeResolutionExceptionTests
{
    [Fact]
    public void StandardConstructors_LeaveZoneNull()
    {
        var inner = new InvalidOperationException();

        Assert.Null(new LocalTimeResolutionException().Zone);
        Assert.Equal("message", new LocalTimeResolutionException("message").Message);
        Assert.Same(inner, new LocalTimeResolutionException("message", inner).InnerException);
    }

    [Fact]
    public void Constructor_NullZone_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new LocalTimeResolutionException(NeravelDateTime.MinValue, null!, isSkippedTime: true));
    }
}
