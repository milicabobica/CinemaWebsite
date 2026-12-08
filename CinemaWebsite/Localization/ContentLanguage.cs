using System.Globalization;

namespace CinemaWebsite.Localization;

public static class ContentLanguage
{
    public static string Select(string original, string? macedonian) =>
        CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "mk" && !string.IsNullOrWhiteSpace(macedonian)
            ? macedonian
            : original;
}
