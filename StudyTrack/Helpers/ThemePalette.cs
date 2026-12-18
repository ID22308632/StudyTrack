namespace StudyTrack.Helpers;

/// <summary>The meaning a coloured badge or icon carries.</summary>
public enum Tone
{
    Neutral,
    Accent,
    Warning,
    Danger,
    Success
}

/// <summary>
/// Colours shared by standard and custom Windows Forms controls.
/// </summary>
public sealed class ThemePalette
{
    public Color WindowBack { get; private init; }
    public Color PanelBack { get; private init; }
    public Color Text { get; private init; }
    public Color MutedText { get; private init; }
    public Color Border { get; private init; }
    public Color GridHeaderBack { get; private init; }
    public Color GridHeaderText { get; private init; }
    public Color GridRowBack { get; private init; }
    public Color GridAltRowBack { get; private init; }
    public Color InputBack { get; private init; }
    public Color InputText { get; private init; }
    public Color ButtonBack { get; private init; }
    public Color ButtonText { get; private init; }
    public Color Accent { get; } = Color.FromArgb(15, 118, 110);

    // Dark teal works on white. Use a lighter teal for text and outlines on dark panels.
    public Color AccentOnPanel => this == Dark ? Color.FromArgb(94, 214, 196) : Accent;
    public Color DrawingText => this == Dark ? Text : Color.Black;
    public Color DrawingMutedText => this == Dark ? Color.FromArgb(179, 183, 193) : Color.DimGray;
    public Color DrawingLine => this == Dark ? Color.FromArgb(78, 82, 94) : Color.FromArgb(229, 231, 235);
    public Color SelectedDayBack => this == Dark ? Color.FromArgb(32, 72, 70) : Color.FromArgb(224, 242, 239);

    private ThemePalette() { }

    public static ThemePalette Light { get; } = new ThemePalette
    {
        WindowBack = Color.FromArgb(245, 245, 247),
        PanelBack = Color.White,
        Text = Color.FromArgb(31, 41, 55),
        MutedText = Color.FromArgb(90, 90, 100),
        Border = Color.FromArgb(229, 229, 235),
        GridHeaderBack = Color.FromArgb(15, 118, 110),
        GridHeaderText = Color.White,
        GridRowBack = Color.White,
        GridAltRowBack = Color.White,
        InputBack = SystemColors.Window,
        InputText = SystemColors.WindowText,
        ButtonBack = Color.White,
        ButtonText = Color.FromArgb(54, 54, 63)
    };

    public static ThemePalette Dark { get; } = new ThemePalette
    {
        WindowBack = Color.FromArgb(30, 31, 36),
        PanelBack = Color.FromArgb(42, 44, 51),
        Text = Color.FromArgb(240, 240, 240),
        MutedText = Color.FromArgb(160, 163, 171),
        Border = Color.FromArgb(58, 61, 70),
        GridHeaderBack = Color.FromArgb(58, 61, 70),
        GridHeaderText = Color.White,
        GridRowBack = Color.FromArgb(42, 44, 51),
        GridAltRowBack = Color.FromArgb(48, 51, 59),
        InputBack = Color.FromArgb(51, 54, 62),
        InputText = Color.FromArgb(240, 240, 240),
        ButtonBack = Color.FromArgb(58, 61, 70),
        ButtonText = Color.White
    };

    // Choose the more readable text colour without changing the course colour.
    public static Color GetContrastingText(Color background)
    {
        // Convert sRGB channels to linear values before calculating relative luminance.
        static double Linear(byte channel)
        {
            double value = channel / 255.0;
            return value <= 0.04045 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
        }

        double luminance = 0.2126 * Linear(background.R) + 0.7152 * Linear(background.G)
            + 0.0722 * Linear(background.B);
        double blackContrast = (luminance + 0.05) / 0.05;
        double whiteContrast = 1.05 / (luminance + 0.05);
        return blackContrast >= whiteContrast ? Color.Black : Color.White;
    }

    /// <summary>
    /// Text and icon colour for a tone, readable on this theme's panels.
    /// </summary>
    public Color GetToneColor(Tone tone)
    {
        bool dark = this == Dark;
        return tone switch
        {
            Tone.Accent => AccentOnPanel,
            Tone.Warning => dark ? Color.FromArgb(255, 194, 120) : Color.FromArgb(146, 64, 14),
            Tone.Danger => dark ? Color.FromArgb(255, 153, 153) : Color.FromArgb(185, 28, 28),
            Tone.Success => dark ? Color.FromArgb(134, 219, 150) : Color.FromArgb(46, 125, 50),
            _ => MutedText
        };
    }

    /// <summary>
    /// A soft background for badges and icon circles: the tone colour mixed into the panel colour.
    /// </summary>
    public Color GetToneBackground(Tone tone, Color panel)
    {
        return Blend(GetToneColor(tone), panel, this == Dark ? 0.22 : 0.12);
    }

    /// <summary>
    /// A soft tint of any colour (such as a course colour) on this theme's panels.
    /// Dark panels need a stronger tint to show the colour at all.
    /// </summary>
    public Color GetTint(Color color, Color panel)
    {
        return Blend(color, panel, this == Dark ? 0.28 : 0.14);
    }

    /// <summary>
    /// Mixes a colour into a background. Amount 0 gives the background, 1 gives the colour.
    /// </summary>
    public static Color Blend(Color color, Color background, double amount)
    {
        amount = Math.Clamp(amount, 0, 1);
        int Mix(int colorChannel, int backChannel) => (int)Math.Round(backChannel + (colorChannel - backChannel) * amount);
        return Color.FromArgb(Mix(color.R, background.R), Mix(color.G, background.G), Mix(color.B, background.B));
    }

    // The dashboard and calendar both show urgency as coloured text.
    public Color GetUrgencyText(string urgency)
    {
        return urgency switch
        {
            "Overdue" => this == Dark ? Color.FromArgb(255, 153, 153) : Color.FromArgb(185, 28, 28),
            "Due Today" or "Due Soon" => this == Dark ? Color.FromArgb(255, 194, 120) : Color.FromArgb(146, 64, 14),
            _ => Text
        };
    }
}
