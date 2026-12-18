using System.Drawing;
using StudyTrack.Helpers;

namespace StudyTrack.Tests;

public class ThemePaletteTests
{
    [Fact]
    public void Blend_MixesTheColourIntoTheBackground()
    {
        Color red = Color.FromArgb(200, 0, 0);
        Color white = Color.FromArgb(255, 255, 255);

        Assert.Equal(white.ToArgb(), ThemePalette.Blend(red, white, 0).ToArgb());
        Assert.Equal(red.ToArgb(), ThemePalette.Blend(red, white, 1).ToArgb());
        Assert.Equal(Color.FromArgb(228, 128, 128).ToArgb(), ThemePalette.Blend(red, white, 0.5).ToArgb());
    }

    [Fact]
    public void Blend_ClampsTheAmount()
    {
        Color blue = Color.FromArgb(0, 0, 255);
        Color black = Color.FromArgb(0, 0, 0);

        Assert.Equal(blue.ToArgb(), ThemePalette.Blend(blue, black, 3).ToArgb());
        Assert.Equal(black.ToArgb(), ThemePalette.Blend(blue, black, -1).ToArgb());
    }

    [Fact]
    public void Tint_IsStrongerOnDarkPanels()
    {
        Color course = Color.FromArgb(59, 130, 246);
        Color lightTint = ThemePalette.Light.GetTint(course, ThemePalette.Light.PanelBack);
        Color darkTint = ThemePalette.Dark.GetTint(course, ThemePalette.Dark.PanelBack);

        // Light mode keeps the tint close to white; Dark mode moves further from its panel.
        Assert.True(lightTint.R > 200 && lightTint.G > 200);
        Assert.True(darkTint.B - ThemePalette.Dark.PanelBack.B > lightTint.B - ThemePalette.Light.PanelBack.B);
    }
}
