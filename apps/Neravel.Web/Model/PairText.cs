using System.Globalization;

namespace Neravel.Web.Model;

/// <summary>Plain-language labels for month pairs.</summary>
public static class PairText
{
    /// <summary>"Pair 1: A+B".</summary>
    public static string Label(NeravelMonthPair pair) => string.Create(
        CultureInfo.InvariantCulture,
        $"Pair {pair.Number}: {pair.FirstMonth.GetLetter()}+{pair.SecondMonth.GetLetter()}");

    /// <summary>"Pair 1 with A · Aren": the pair of <paramref name="month"/>, naming its partner.</summary>
    public static string WithPartner(int year, NeravelMonth month)
    {
        var pair = NeravelMonthPair.FromMonth(year, month);
        NeravelMonth partner = pair.FirstMonth == month ? pair.SecondMonth : pair.FirstMonth;
        return string.Create(CultureInfo.InvariantCulture, $"Pair {pair.Number} with {MonthText.Label(partner)}");
    }
}
