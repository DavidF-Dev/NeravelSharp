using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Neravel.Web.Layout;
using Neravel.Web.Pages;
using Neravel.Web.Services;

namespace Neravel.Web.Tests.Pages;

/// <summary>Renders each page at 15:00 on 15 January 2027 in London: 2027-B01 625:000.</summary>
public sealed class PageTests : IDisposable
{
    private readonly BunitContext _context = new();

    public PageTests()
    {
        _context.JSInterop.Mode = JSRuntimeMode.Loose;
        _context.Services.AddSingleton<TimeProvider>(new FixedTimeProvider(Zones.ExampleInstant, Zones.London));
        _context.Services.AddSingleton<ISettingsStore>(new MemorySettingsStore("Europe/London"));
        _context.Services.AddScoped<TimeZoneService>();
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public void Now_ShowsTheClockTodayAndWorld()
    {
        var page = _context.Render<Now>();

        Assert.Equal("62:50", page.Find(".clock-main").TextContent);
        Assert.Equal(":00", page.Find(".clock-ticks").TextContent);
        Assert.Contains("62.50%", page.Find(".clock-percent").TextContent, StringComparison.Ordinal);
        Assert.Contains("15:00:00", page.Markup, StringComparison.Ordinal);
        Assert.Equal("Bernal 01, 2027", page.Find(".today-words").TextContent);
        Assert.Contains("Pair 1: A+B", page.Markup, StringComparison.Ordinal);
        Assert.Contains("B04 (18 Jan) and B11 (25 Jan)", page.Markup, StringComparison.Ordinal);
        Assert.Contains("625 000", page.Markup, StringComparison.Ordinal);
        Assert.Equal(3, page.FindAll(".world-row").Count);
    }

    [Fact]
    public void Now_AddingACity_AddsAWorldRow()
    {
        var page = _context.Render<Now>();

        page.Find("#add-city").Change("Asia/Kolkata");

        Assert.Equal(4, page.FindAll(".world-row").Count);
        Assert.Contains("Mumbai", page.Markup, StringComparison.Ordinal);
    }

    [Fact]
    public void Now_ChoosingAZone_ChangesTheClock()
    {
        var page = _context.Render<Now>();

        page.Find(".link-button").Click();
        page.Find("#zone-select").Change("Asia/Tokyo");

        Assert.Equal("00:00", page.Find(".clock-main").TextContent);
        Assert.Equal("Bernal 02, 2027", page.Find(".today-words").TextContent);
    }

    [Fact]
    public void Calendar_OpensOnTheCurrentMonthWithTodayMarked()
    {
        var page = _context.Render<Calendar>();

        Assert.Contains("Bernal", page.Find("h1").TextContent, StringComparison.Ordinal);
        Assert.Contains("15 – 28 January 2027", page.Markup, StringComparison.Ordinal);
        Assert.Equal(14, page.FindAll(".month-grid .day").Count);
        Assert.Single(page.FindAll(".day.today"));
        Assert.Empty(page.FindAll(".threshold-days"));
    }

    [Fact]
    public void Calendar_MonthZ_ShowsThresholdDays()
    {
        _context.Services.GetRequiredService<NavigationManager>().NavigateTo("calendar?year=2028&month=Z");

        var page = _context.Render<Calendar>();

        Assert.Equal(2, page.FindAll(".threshold-days .day").Count);
    }

    [Fact]
    public void Calendar_TappingADay_ShowsItsDetails()
    {
        var page = _context.Render<Calendar>();

        page.FindAll(".month-grid .day")[13].Click();

        Assert.Equal("Bernal 14, 2027", page.Find("#panel-heading").TextContent);
        Assert.Contains("28 Jan 2027", page.Find(".details").TextContent, StringComparison.Ordinal);
    }

    [Fact]
    public void Calendar_BadYear_ShowsAMessage()
    {
        var page = _context.Render<Calendar>();

        page.Find("#calendar-year").Change("abc");

        Assert.Equal("Enter a year from 1 to 9999.", page.Find("#calendar-year-error").TextContent);
    }

    [Fact]
    public void Year_ShowsThirteenPairsAndTheThresholdDay()
    {
        var page = _context.Render<YearPage>();

        Assert.Equal("2027", page.Find("h1").TextContent);
        Assert.Equal(13, page.FindAll(".pair").Count);
        Assert.Equal(26, page.FindAll(".tile").Count);
        Assert.Single(page.FindAll(".tile.current"));
        Assert.Contains("Z15", page.Find(".threshold-list").TextContent, StringComparison.Ordinal);
    }

    [Fact]
    public void Convert_StartsOnNowAndConvertsBothWays()
    {
        var page = _context.Render<ConvertPage>();

        Assert.Contains("Bernal 01, 2027", page.Markup, StringComparison.Ordinal);
        Assert.Contains("625:000", page.Markup, StringComparison.Ordinal);

        page.Find("#civil-date").Input("2028-12-31");
        Assert.Contains("2028-Z16", page.Markup, StringComparison.Ordinal);

        page.Find("#neravel-length").Input("abc");
        Assert.Equal("Enter a number of Neravel hours, such as 6.25.", page.Find("#neravel-length-error").TextContent);
    }

    [Fact]
    public void Learn_ShowsComputedFactsAndAnchors()
    {
        var page = _context.Render<Learn>();

        Assert.Contains("14.4 minutes", page.Markup, StringComparison.Ordinal);
        Assert.Contains("291:666", page.Markup, StringComparison.Ordinal);
        foreach (string anchor in new[] { "why", "calendar", "clock", "threshold", "pairs", "zones", "source" })
        {
            Assert.NotNull(page.Find($"#{anchor}"));
        }
    }

    [Fact]
    public void Learn_LinksToTheNeravelWebsiteAndSaysItIsIndependent()
    {
        var page = _context.Render<Learn>();

        Assert.NotNull(page.Find("#source a[href='http://neravel.com/']"));
        Assert.NotNull(page.Find("#source a[href='http://neravel.com/manifesto.html']"));
        Assert.Contains("not affiliated with Neravel's authors", page.Find("#source").TextContent, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("", true)]
    [InlineData("calendar", true)]
    [InlineData("learn", false)]
    [InlineData("learn#clock", false)]
    public void Footer_LinksToLearn_ExceptOnLearn(string path, bool linked)
    {
        _context.Services.GetRequiredService<NavigationManager>().NavigateTo(path);

        var layout = _context.Render<MainLayout>(parameters => parameters.Add(p => p.Body, (RenderFragment)(_ => { })));

        Assert.Equal(linked, layout.FindAll(".site-footer a[href='learn']").Count == 1);
    }

    [Fact]
    public void Pages_EachHaveOneMainHeading()
    {
        Assert.Single(_context.Render<Now>().FindAll("h1"));
        Assert.Single(_context.Render<Calendar>().FindAll("h1"));
        Assert.Single(_context.Render<YearPage>().FindAll("h1"));
        Assert.Single(_context.Render<ConvertPage>().FindAll("h1"));
        Assert.Single(_context.Render<Learn>().FindAll("h1"));
    }

    [Fact]
    public void NavBar_MarksTheCurrentPage()
    {
        _context.Services.GetRequiredService<NavigationManager>().NavigateTo("year");

        var nav = _context.Render<NavBar>();

        var current = nav.Find("[aria-current=page]");
        Assert.Contains("Year", current.TextContent, StringComparison.Ordinal);
    }
}
