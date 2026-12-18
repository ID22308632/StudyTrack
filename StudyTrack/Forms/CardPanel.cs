using System.ComponentModel;
using System.Drawing.Drawing2D;
using StudyTrack.Helpers;

namespace StudyTrack.Forms;

/// <summary>Which edge of a card shows a coloured strip.</summary>
public enum CardAccentSide
{
    None,
    Left,
    Top
}

/// <summary>
/// A white (or dark) card with slightly rounded corners, a thin border and an
/// optional coloured strip. Child controls are placed inside it in the Designer.
/// </summary>
public class CardPanel : Panel
{
    private static readonly Color DefaultAccent = Color.FromArgb(15, 118, 110);
    private CardAccentSide accentSide = CardAccentSide.None;
    private Color accentColor = DefaultAccent;
    private int cornerRadius = 8;

    public CardPanel()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Color.White;
    }

    [Category("Appearance"), DefaultValue(CardAccentSide.None)]
    public CardAccentSide AccentSide
    {
        get => accentSide;
        set { accentSide = value; Invalidate(); }
    }

    [Category("Appearance")]
    public Color AccentColor
    {
        get => accentColor;
        set { accentColor = value; Invalidate(); }
    }

    [Category("Appearance"), DefaultValue(8)]
    public int CornerRadius
    {
        get => cornerRadius;
        set { cornerRadius = Math.Max(0, value); Invalidate(); }
    }

    // Lets the Designer know when AccentColor differs from the default.
    private bool ShouldSerializeAccentColor() => accentColor != DefaultAccent;
    private void ResetAccentColor() => AccentColor = DefaultAccent;

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        Graphics graphics = e.Graphics;
        // The area outside the rounded corners shows the page behind the card.
        graphics.Clear(Parent?.BackColor ?? BackColor);
        if (Width < 4 || Height < 4) return;

        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
        using GraphicsPath shape = CreateRoundedRectangle(bounds, LogicalToDeviceUnits(cornerRadius));
        using SolidBrush fill = new SolidBrush(BackColor);
        graphics.FillPath(fill, shape);

        if (accentSide != CardAccentSide.None)
        {
            int thickness = LogicalToDeviceUnits(4);
            Rectangle strip = accentSide == CardAccentSide.Left
                ? new Rectangle(0, 0, thickness, Height)
                : new Rectangle(0, 0, Width, thickness);
            GraphicsState state = graphics.Save();
            graphics.SetClip(shape);
            using SolidBrush accent = new SolidBrush(accentColor);
            graphics.FillRectangle(accent, strip);
            graphics.Restore(state);
        }

        using Pen border = new Pen(ThemeManager.Current.Border);
        graphics.DrawPath(border, shape);
    }

    protected override void OnParentBackColorChanged(EventArgs e)
    {
        base.OnParentBackColorChanged(e);
        Invalidate();
    }

    /// <summary>A rectangle with rounded corners; also used by the other dashboard controls.</summary>
    public static GraphicsPath CreateRoundedRectangle(RectangleF bounds, float radius)
    {
        GraphicsPath path = new GraphicsPath();
        float diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
        if (diameter <= 0)
        {
            path.AddRectangle(bounds);
            return path;
        }

        path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
