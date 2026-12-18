using System.ComponentModel;
using System.Drawing.Text;
using StudyTrack.Helpers;

namespace StudyTrack.Forms;

/// <summary>
/// A sidebar navigation button with an icon on the left and a light edge
/// marking the page that is currently open.
/// </summary>
public class SidebarButton : Button
{
    private static readonly Color ActiveEdge = Color.FromArgb(244, 182, 200);
    private string iconGlyph = string.Empty;
    private bool isActive;

    /// <summary>An icon character from Segoe MDL2 Assets, for example "\uE787".</summary>
    [Category("Appearance"), DefaultValue("")]
    public string IconGlyph
    {
        get => iconGlyph;
        set { iconGlyph = value ?? string.Empty; Invalidate(); }
    }

    /// <summary>True for the page that is currently shown.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsActive
    {
        get => isActive;
        set { isActive = value; Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        base.OnPaint(pevent);
        Graphics graphics = pevent.Graphics;

        if (isActive)
        {
            using SolidBrush edge = new SolidBrush(ActiveEdge);
            graphics.FillRectangle(edge, 0, 0, LogicalToDeviceUnits(4), Height);
        }

        if (iconGlyph.Length == 0) return;
        graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        using Font icon = AppFonts.Create(IconBadge.IconFont, 13F);
        using SolidBrush brush = new SolidBrush(ForeColor);
        using StringFormat centered = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };
        int iconLeft = LogicalToDeviceUnits(22);
        int iconWidth = LogicalToDeviceUnits(22);
        graphics.DrawString(iconGlyph, icon, brush, new Rectangle(iconLeft, 0, iconWidth, Height), centered);
    }
}
