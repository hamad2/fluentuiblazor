using CCFluentBlazor.Branding;
using Microsoft.FluentUI.AspNetCore.Components;

namespace CCFluentBlazor.Public.UI.Core.Theme
{
    public static class UiTheme
    {
        private const string BrandHover = "#22337F";
        private const string BrandPressed = "#1D2B6A";
        private const string SurfacePressed = "#DCE6EF";

        // Generate Fluent's complete light palette from the exact county brand color.
        public static readonly ThemeSettings Settings = new(
            Color: CountyColors.Blue,
            HueTorsion: 0,
            Vibrancy: 0,
            Mode: ThemeMode.Light,
            IsExact: true);

        public static async Task ApplyAsync(IThemeService themeService)
        {
            var theme = await themeService.CreateCustomThemeAsync(Settings);

            var brand = theme.Colors.Brand;
            brand.Background = CountyColors.Blue;
            brand.BackgroundHover = BrandHover;
            brand.BackgroundPressed = BrandPressed;
            brand.BackgroundSelected = CountyColors.NavigationBlue;
            brand.Foreground1 = CountyColors.Blue;
            brand.Foreground2 = CountyColors.DarkBlue;
            brand.ForegroundLink = CountyColors.Link;
            brand.ForegroundLinkHover = BrandHover;
            brand.ForegroundLinkPressed = BrandPressed;
            brand.Stroke1 = CountyColors.Blue;

            var compound = theme.Colors.Compound;
            compound.BrandBackground = CountyColors.Blue;
            compound.BrandBackgroundHover = BrandHover;
            compound.BrandBackgroundPressed = BrandPressed;
            compound.BrandForeground1 = CountyColors.Blue;
            compound.BrandStroke = CountyColors.Blue;

            var neutral = theme.Colors.Neutral;
            neutral.Background1 = CountyColors.White;
            neutral.Background2 = CountyColors.LightGrey;
            neutral.Background1Hover = CountyColors.PanelBackground;
            neutral.Background1Pressed = SurfacePressed;
            neutral.Foreground1 = CountyColors.StandardText;
            neutral.Foreground2 = CountyColors.DarkGrey;
            neutral.ForegroundDisabled = CountyColors.DarkGrey;
            neutral.ForegroundOnBrand = CountyColors.White;
            neutral.Stroke1 = CountyColors.ControlBorder;
            neutral.Stroke1Hover = CountyColors.DarkGrey;
            neutral.Stroke1Pressed = CountyColors.DarkBlue;
            neutral.Stroke2 = CountyColors.PanelBorder;
            neutral.StrokeAccessible = CountyColors.ControlBorder;
            theme.Colors.Stroke.Focus2 = CountyColors.Blue;
            theme.Colors.Subtle.BackgroundHover = CountyColors.PanelBackground;
            theme.Colors.Subtle.BackgroundPressed = SurfacePressed;

            var status = theme.Colors.Status;
            status.SuccessForeground1 = CountyColors.Success;
            status.SuccessForeground2 = CountyColors.Success;
            status.SuccessForeground3 = CountyColors.Success;
            status.WarningForeground1 = CountyColors.Warning;
            status.WarningForeground2 = CountyColors.Warning;
            status.WarningForeground3 = CountyColors.Warning;
            status.DangerForeground1 = CountyColors.Error;
            status.DangerForeground2 = CountyColors.Error;
            status.DangerForeground3 = CountyColors.Error;

            theme.Fonts.Family.Base = CountyTypography.CssFontFamily;
            theme.Fonts.Size.Base100 = CountyTypography.CaptionFontSize;
            theme.Fonts.Size.Base200 = CountyTypography.Body2FontSize;
            theme.Fonts.Size.Base300 = CountyTypography.Body1FontSize;
            theme.Fonts.Size.Base400 = CountyTypography.H6FontSize;
            theme.Fonts.Size.Base500 = CountyTypography.H5FontSize;
            theme.Fonts.Size.Base600 = CountyTypography.H4FontSize;
            theme.Fonts.Size.Hero700 = CountyTypography.H3FontSize;
            theme.Fonts.Size.Hero800 = CountyTypography.H2FontSize;
            theme.Fonts.Size.Hero900 = CountyTypography.H1FontSize;
            theme.Fonts.Weight.Regular = int.Parse(CountyTypography.BodyWeight);
            theme.Fonts.Weight.Medium = int.Parse(CountyTypography.HeadingWeight);
            theme.Fonts.Weight.Semibold = int.Parse(CountyTypography.ButtonWeight);
            theme.Borders.Radius.Medium = "5px";

            await themeService.SetThemeAsync(theme);
        }
    }
}
