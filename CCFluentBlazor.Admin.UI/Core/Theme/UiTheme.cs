using CCFluentBlazor.Branding;
using Microsoft.FluentUI.AspNetCore.Components;

namespace CCFluentBlazor.Admin.UI.Core.Theme
{
    public static class UiTheme
    {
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
            brand.BackgroundHover = CountyColors.BlueAccent01;
            brand.BackgroundPressed = CountyColors.DarkBlue;
            brand.BackgroundSelected = CountyColors.NavigationBlue;
            brand.Foreground1 = CountyColors.Blue;
            brand.Foreground2 = CountyColors.DarkBlue;
            brand.ForegroundLink = CountyColors.Link;
            brand.ForegroundLinkHover = CountyColors.Blue;
            brand.ForegroundLinkPressed = CountyColors.DarkBlue;
            brand.Stroke1 = CountyColors.Blue;

            var compound = theme.Colors.Compound;
            compound.BrandBackground = CountyColors.Blue;
            compound.BrandBackgroundHover = CountyColors.BlueAccent01;
            compound.BrandBackgroundPressed = CountyColors.DarkBlue;
            compound.BrandForeground1 = CountyColors.Blue;
            compound.BrandStroke = CountyColors.Blue;

            var neutral = theme.Colors.Neutral;
            neutral.Background1 = CountyColors.White;
            neutral.Background2 = CountyColors.LightGrey;
            neutral.Background1Hover = CountyColors.PanelBackground;
            neutral.Foreground1 = CountyColors.StandardText;
            neutral.Foreground2 = CountyColors.DarkGrey;
            neutral.ForegroundOnBrand = CountyColors.White;
            neutral.Stroke1 = CountyColors.ControlBorder;
            neutral.Stroke2 = CountyColors.PanelBorder;
            neutral.StrokeAccessible = CountyColors.ControlBorder;
            theme.Colors.Stroke.Focus2 = CountyColors.Blue;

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
