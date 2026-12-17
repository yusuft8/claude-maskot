using System;
using System.Globalization;
using System.Windows.Markup;

namespace ClaudeMaskot;

// Turkish on a Turkish Windows, English everywhere else.
public static class L
{
    public static readonly bool Turkish = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "tr";
    public static readonly CultureInfo Culture = new(Turkish ? "tr-TR" : "en-GB");

    public static string T(string turkish, string english) => Turkish ? turkish : english;
    public static string Percent(double value, string format = "0") =>
        Turkish ? "%" + value.ToString(format, Culture) : value.ToString(format, Culture) + "%";
}

// The same in XAML: Text="{local:T 'Türkçe', 'English'}"
public sealed class TExtension(string turkish, string english) : MarkupExtension
{
    public override object ProvideValue(IServiceProvider services) => L.T(turkish, english);
}
