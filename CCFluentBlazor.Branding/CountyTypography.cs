namespace CCFluentBlazor.Branding
{
    /// <summary>County typography defaults, independent of UI component libraries.</summary>
    public static class CountyTypography
    {
        public const string FontStylesheetUrl = "https://fonts.googleapis.com/css2?family=Noto+Sans:ital,wght@0,100..900;1,100..900&family=Roboto+Flex:wght@100..1000&family=Vazirmatn:wght@100..900&display=swap";

        public static IReadOnlyList<string> FontFamilies { get; } = Array.AsReadOnly(new[]
        {
            "Vazirmatn",
            "Roboto Flex",
            "Noto Sans",
            "sans-serif"
        });

        public static string CssFontFamily => string.Join(", ", FontFamilies);

        public const string HeadingWeight = "500";
        public const string HeadingLineHeight = "1.2";
        public const string H1FontSize = "1.75rem";
        public const string H2FontSize = "1.6rem";
        public const string H3FontSize = "1.45rem";
        public const string H4FontSize = "1.3rem";
        public const string H5FontSize = "1.22rem";
        public const string H6FontSize = "1.15rem";

        public const string BodyWeight = "400";
        public const string BodyLineHeight = "1.5";
        public const string Body1FontSize = "1rem";
        public const string Body2FontSize = "0.875rem";
        public const string CaptionFontSize = "0.8125rem";
        public const string ButtonWeight = "600";
    }
}
