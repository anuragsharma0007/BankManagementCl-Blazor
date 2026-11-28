using System.Globalization;

namespace BlazorBank;

public static class Fmt
{
    private static readonly CultureInfo India = CultureInfo.GetCultureInfo("en-IN");

    public static string Money(double value)
    {
        return value.ToString("C", India);
    }
}
