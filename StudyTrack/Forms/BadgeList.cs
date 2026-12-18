using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using StudyTrack.Helpers;

namespace StudyTrack.Forms;

/// <summary>One row of a BadgeList, prepared by the page that shows it.</summary>
public sealed record BadgeListRow(string Title, string Subtitle, Color MarkerColor, string BadgeText, Tone BadgeTone);

/// <summary>
/// Draws a short list of rows: course marker, title, a grey subtitle and a coloured
/// badge such as "3 days late" or "45 min". It never loads its own data.
/// </summary>
public class BadgeList : Control
{
    private List<BadgeListRow> rows = new();
    private string emptyText = "Nothing to show yet";

    public BadgeList()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
            ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);
        Font = AppFonts.Create(AppFonts.Body, 10F);
    }

    [Category("Appearance"), DefaultValue("Nothing to show yet")]
    public string EmptyText
    {
        get => emptyText;
        set { emptyText = value ?? string.Empty; Invalidate(); }
    }

    public void SetData(IEnumerable<BadgeListRow> items)
    {
        rows = items.ToList();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        ThemePalette palette = ThemeManager.Current;
        Graphics graphics = e.Graphics;
        graphics.Clear(BackColor);
        using SolidBrush muted = new SolidBrush(palette.MutedText);
        try
        {
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            if (rows.Count == 0)
            {
                using StringFormat centered = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                graphics.DrawString(emptyText, Font, muted, ClientRectangle, centered);
                return;
            }

            using Font small = AppFonts.Create(AppFonts.Body, 9F);
            using Font badgeFont = AppFonts.Create(AppFonts.Body, 9F);
            using SolidBrush text = new SolidBrush(palette.Text);
            using Pen line = new Pen(palette.DrawingLine);
            using StringFormat oneLine = new StringFormat
            {
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            };

            int rowHeight = LogicalToDeviceUnits(50);
            int markerSize = LogicalToDeviceUnits(CourseDisplay.MarkerSize);
            int gap = LogicalToDeviceUnits(10);
            int badgeHeight = LogicalToDeviceUnits(24);
            int badgePadding = LogicalToDeviceUnits(10);
            float titleHeight = Font.GetHeight(graphics);
            float courseHeight = small.GetHeight(graphics);

            for (int index = 0; index < rows.Count; index++)
            {
                int top = index * rowHeight;
                if (top + rowHeight > Height) break; // only whole rows are shown
                BadgeListRow row = rows[index];
                if (index > 0) graphics.DrawLine(line, 0, top, Width, top);

                Rectangle marker = new Rectangle(0, top + (rowHeight - markerSize) / 2, markerSize, markerSize);
                CourseDisplay.DrawMarker(graphics, marker, row.MarkerColor);

                // The badge sits on the right; the text gets whatever space is left.
                Tone tone = row.BadgeTone;
                float badgeWidth = graphics.MeasureString(row.BadgeText, badgeFont).Width + badgePadding * 2;
                RectangleF badge = new RectangleF(Width - badgeWidth - 1, top + (rowHeight - badgeHeight) / 2F,
                    badgeWidth, badgeHeight);
                using (GraphicsPath pill = CardPanel.CreateRoundedRectangle(badge, badgeHeight / 2F))
                using (SolidBrush pillBack = new SolidBrush(palette.GetToneBackground(tone, BackColor)))
                using (SolidBrush pillText = new SolidBrush(tone == Tone.Neutral ? palette.Text : palette.GetToneColor(tone)))
                using (StringFormat centered = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    graphics.FillPath(pillBack, pill);
                    graphics.DrawString(row.BadgeText, badgeFont, pillText, badge, centered);
                }

                float textLeft = markerSize + gap;
                float textWidth = Math.Max(1, badge.Left - gap - textLeft);
                float textTop = top + (rowHeight - titleHeight - courseHeight) / 2;
                graphics.DrawString(row.Title, Font, text, new RectangleF(textLeft, textTop, textWidth, titleHeight), oneLine);
                graphics.DrawString(row.Subtitle, small, muted,
                    new RectangleF(textLeft, textTop + titleHeight, textWidth, courseHeight), oneLine);
            }
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);
            graphics.DrawString("This list is unavailable. Please open the page again.", Font, muted, ClientRectangle);
        }
    }
}
