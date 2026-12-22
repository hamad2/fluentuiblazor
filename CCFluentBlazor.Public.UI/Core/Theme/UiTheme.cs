using CCFluentBlazor.Branding;
using MudBlazor;

namespace CCFluentBlazor.Public.UI.Core.Theme
{
    public static class UiTheme
    {
        public static readonly MudTheme Theme = new()
        {
            PaletteLight = new PaletteLight
            {
                Primary = CountyColors.Blue,
                PrimaryContrastText = CountyColors.White,
                Secondary = CountyColors.NavigationBlue,
                SecondaryContrastText = CountyColors.White,
                Info = CountyColors.Information,
                InfoContrastText = CountyColors.White,
                Success = CountyColors.Success,
                SuccessContrastText = CountyColors.White,
                Warning = CountyColors.Warning,
                WarningContrastText = CountyColors.White,
                Error = CountyColors.Error,
                ErrorContrastText = CountyColors.White,
                Dark = CountyColors.DarkBlue,
                AppbarBackground = CountyColors.HeaderBlue,
                AppbarText = CountyColors.White,
                Background = CountyColors.LightGrey,
                Surface = CountyColors.White,
                TextPrimary = CountyColors.StandardText,
                TextSecondary = CountyColors.DarkGrey,
                LinesDefault = CountyColors.MediumGrey,
                LinesInputs = CountyColors.ControlBorder,
                TableLines = CountyColors.MediumGrey,
                TableHover = CountyColors.PanelBackground,
                TableStriped = CountyColors.LightGrey
            },
            Typography = new Typography
            {
                Default = Body<DefaultTypography>(CountyTypography.Body1FontSize),
                H1 = Heading<H1Typography>(CountyTypography.H1FontSize),
                H2 = Heading<H2Typography>(CountyTypography.H2FontSize),
                H3 = Heading<H3Typography>(CountyTypography.H3FontSize),
                H4 = Heading<H4Typography>(CountyTypography.H4FontSize),
                H5 = Heading<H5Typography>(CountyTypography.H5FontSize),
                H6 = Heading<H6Typography>(CountyTypography.H6FontSize),
                Body1 = Body<Body1Typography>(CountyTypography.Body1FontSize),
                Body2 = Body<Body2Typography>(CountyTypography.Body2FontSize),
                Caption = Body<CaptionTypography>(CountyTypography.CaptionFontSize),
                Subtitle1 = new Subtitle1Typography { FontFamily = CountyTypography.FontFamilies.ToArray() },
                Subtitle2 = new Subtitle2Typography { FontFamily = CountyTypography.FontFamilies.ToArray() },
                Overline = new OverlineTypography { FontFamily = CountyTypography.FontFamilies.ToArray() },
                Button = new ButtonTypography
                {
                    FontFamily = CountyTypography.FontFamilies.ToArray(),
                    FontWeight = CountyTypography.ButtonWeight,
                    TextTransform = "none"
                }
            },
            LayoutProperties = new LayoutProperties { DefaultBorderRadius = "5px" }
        };

        private static T Heading<T>(string fontSize) where T : BaseTypography, new() => new()
        {
            FontFamily = CountyTypography.FontFamilies.ToArray(),
            FontSize = fontSize,
            FontWeight = CountyTypography.HeadingWeight,
            LineHeight = CountyTypography.HeadingLineHeight,
            LetterSpacing = "normal"
        };

        private static T Body<T>(string fontSize) where T : BaseTypography, new() => new()
        {
            FontFamily = CountyTypography.FontFamilies.ToArray(),
            FontSize = fontSize,
            FontWeight = CountyTypography.BodyWeight,
            LineHeight = CountyTypography.BodyLineHeight,
            LetterSpacing = "normal"
        };
    }
}
