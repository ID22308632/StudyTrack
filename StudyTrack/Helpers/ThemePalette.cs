namespace StudyTrack.Helpers;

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
    public Color Accent { get; } = Color.FromArgb(139, 30, 63);

    // Maroon works on white. Use a lighter rose for text and outlines on dark panels.
    public Color AccentOnPanel => this == Dark ? Color.FromArgb(255, 166, 193) : Accent;
    public Color DrawingText => this == Dark ? Text : Color.Black;
    public Color DrawingMutedText => this == Dark ? Color.FromArgb(179, 183, 193) : Color.DimGray;
    public Color DrawingLine => this == Dark ? Color.FromArgb(78, 82, 94) : Color.FromArgb(229, 231, 235);
    public Color SelectedDayBack => this == Dark ? Color.FromArgb(103, 50, 73) : Color.FromArgb(248, 232, 238);

    private ThemePalette() { }

    public static ThemePalette Light { get; } = new ThemePalette
    {
        WindowBack = Color.FromArgb(245, 245, 247),
        PanelBack = Color.White,
        Text = Color.FromArgb(31, 41, 55),
        MutedText = Color.FromArgb(90, 90, 100),
        Border = Color.FromArgb(229, 229, 235),
        GridHeaderBack = Color.FromArgb(139, 30, 63),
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
