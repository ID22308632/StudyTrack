using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using StudyTrack.Forms;

namespace StudyTrack.Helpers;

/// <summary>
/// Applies the selected colours without changing control contents or layout.
/// </summary>
public static class ThemeManager
{
    public static string CurrentName { get; private set; } = "Light";
    public static ThemePalette Current { get; private set; } = ThemePalette.Light;
    public static event EventHandler? ThemeChanged;

    // Remember Designer variations (such as muted captions and button hover colours).
    // Weak keys let Windows release pages when the user navigates away.
    private static readonly ConditionalWeakTable<Control, DesignerColors> originalColors = new();

    private sealed class DesignerColors
    {
        public Color Back { get; }
        public Color Fore { get; }
        public Color MouseOver { get; }
        public Color MouseDown { get; }

        public DesignerColors(Control control)
        {
            Back = control.BackColor;
            Fore = control.ForeColor;
            // This runs once per control. WinForms draws disabled text differently.
            if (control is Button or NumericUpDown)
                control.EnabledChanged += Control_EnabledChanged;

            // Windows forgets the scroll bar style when it recreates a control's window.
            if (HasNativeScrollBars(control))
                control.HandleCreated += Control_HandleCreated;

            if (control is Button button)
            {
                MouseOver = button.FlatAppearance.MouseOverBackColor;
                MouseDown = button.FlatAppearance.MouseDownBackColor;
            }
        }
    }

    private static void Control_EnabledChanged(object? sender, EventArgs e)
    {
        Apply(sender as Control);
    }

    private static void Control_HandleCreated(object? sender, EventArgs e)
    {
        if (sender is Control control) ApplyNativeScrollBars(control);
    }

    // Scroll bars are drawn by Windows, not by WinForms, so BackColor does not change them.
    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
    private static extern int SetWindowTheme(IntPtr window, string? subAppName, string? subIdList);

    private static bool HasNativeScrollBars(Control control) =>
        control is ScrollBar or TextBoxBase or ListBox ||
        (control is ScrollableControl scrollable && scrollable.AutoScroll && control is not Form);

    /// <summary>
    /// Uses the dark scroll bars built into Windows 10 and 11 in Dark mode, and the normal
    /// ones in Light mode. Older Windows versions simply keep the normal style.
    /// </summary>
    private static void ApplyNativeScrollBars(Control control)
    {
        if (!control.IsHandleCreated || control.IsDisposed) return;
        bool dark = Current == ThemePalette.Dark;
        SetWindowTheme(control.Handle, dark ? "DarkMode_Explorer" : null, null);
    }

    public static void SetTheme(string? name)
    {
        string nextName = string.Equals(name, "Dark", StringComparison.OrdinalIgnoreCase) ? "Dark" : "Light";
        if (nextName == CurrentName) return;

        CurrentName = nextName;
        Current = nextName == "Dark" ? ThemePalette.Dark : ThemePalette.Light;
        try
        {
            ThemeChanged?.Invoke(null, EventArgs.Empty);
        }
        catch (Exception exception) { Debug.WriteLine(exception); }
    }

    public static void Apply(Control? root)
    {
        if (root is null || root.IsDisposed || root.Disposing) return;

        try
        {
            if (root.Name is "sidebarPanel" or "colorButton")
            {
                // Not recoloured, but still needs readable fonts on older Windows.
                AppFonts.ReplaceMissingFonts(root);
                return;
            }

            // Let the card style its labels without recolouring the course strip.
            if (root is CourseCardControl card)
            {
                AppFonts.ReplaceMissingFonts(card);
                card.ApplyTheme(Current);
                return;
            }

            // On PCs without the app's fonts (such as Windows 10), use Segoe UI instead.
            AppFonts.ReplaceMissingFont(root);

            // These controls draw their own text and lines each time they repaint.
            if (root is TasksPerCourseChart or CompletionDonutChart or CalendarGrid or
                BadgeList or IconBadge or ProgressLine or CourseDot or
                ProgressRing or ToggleSwitch or ActionRow or PillLabel)
            {
                root.BackColor = Current.PanelBack;
                root.ForeColor = Current.DrawingText;
                root.Invalidate();
                return;
            }

            // Visit children before changing the colours they inherit from their parent.
            foreach (Control child in root.Controls) Apply(child);

            DesignerColors original = originalColors.GetValue(root, control => new DesignerColors(control));
            bool dark = Current == ThemePalette.Dark;
            switch (root)
            {
                case Form or UserControl:
                    root.BackColor = Current.WindowBack;
                    root.ForeColor = dark ? Current.Text : original.Fore;
                    break;
                case Panel or GroupBox:
                    // Keep the gaps around white cards the same colour as the page.
                    if (original.Back == Current.Accent) break;
                    root.BackColor = original.Back == ThemePalette.Light.WindowBack
                        ? Current.WindowBack : Current.PanelBack;
                    root.ForeColor = dark ? Current.Text : original.Fore;
                    break;
                case Label label:
                    if (original.Fore == Current.Accent)
                        label.ForeColor = Current.AccentOnPanel;
                    else if (original.Fore == ThemePalette.Light.Text || original.Fore.IsSystemColor ||
                        original.Fore == Color.Black)
                        label.ForeColor = dark ? Current.Text : original.Fore;
                    else if (IsMutedCaption(original.Fore))
                        label.ForeColor = dark ? Current.MutedText : original.Fore;
                    break;
                case CheckBox:
                    root.ForeColor = dark ? Current.Text : original.Fore;
                    break;
                case NumericUpDown when !root.Enabled:
                    // Pair the native grey disabled text with its system background.
                    root.BackColor = SystemColors.Control;
                    root.ForeColor = SystemColors.GrayText;
                    break;
                case TextBox { BorderStyle: BorderStyle.None, Parent: CardPanel }:
                case ListBox { DrawMode: not DrawMode.Normal }:
                    // A borderless search box inside a card, and a list that draws its own rows,
                    // blend into the card instead of showing a lighter input box in Dark mode.
                    root.BackColor = Current.PanelBack;
                    root.ForeColor = Current.Text;
                    break;
                case TextBox or ComboBox or NumericUpDown or DateTimePicker or ListBox:
                    root.BackColor = Current.InputBack;
                    root.ForeColor = Current.InputText;
                    if (root is ComboBox combo)
                    {
                        combo.FlatStyle = dark ? FlatStyle.Flat : FlatStyle.Standard;
                        // Windows otherwise paints the closed dropdown in system colours.
                        combo.DrawItem -= DrawDarkItem;
                        if (dark) combo.DrawItem += DrawDarkItem;
                        combo.DrawMode = dark ? DrawMode.OwnerDrawFixed : DrawMode.Normal;
                    }
                    if (root is DateTimePicker picker)
                    {
                        picker.CalendarMonthBackground = Current.InputBack;
                        picker.CalendarForeColor = Current.InputText;
                        picker.CalendarTitleBackColor = dark ? Current.GridHeaderBack : SystemColors.ActiveCaption;
                        picker.CalendarTitleForeColor = dark ? Current.GridHeaderText : SystemColors.ActiveCaptionText;
                        picker.CalendarTrailingForeColor = dark ? Current.MutedText : SystemColors.GrayText;
                    }
                    break;
                case Button button:
                    ApplyButton(button, original);
                    break;
                case DataGridView grid:
                    ApplyGrid(grid);
                    break;
            }

            if (HasNativeScrollBars(root)) ApplyNativeScrollBars(root);
        }
        catch (Exception exception)
        {
            // A control being closed or recreated must not interrupt navigation.
            Debug.WriteLine(exception);
        }
    }

    private static void DrawDarkItem(object? sender, DrawItemEventArgs e)
    {
        if (sender is not ComboBox combo) return;

        bool highlight = e.State.HasFlag(DrawItemState.Selected) &&
                         !e.State.HasFlag(DrawItemState.ComboBoxEdit);
        using var background = new SolidBrush(highlight ? Current.Accent : Current.InputBack);
        e.Graphics.FillRectangle(background, e.Bounds);

        string? text = e.Index >= 0 && e.Index < combo.Items.Count
            ? combo.GetItemText(combo.Items[e.Index])
            : combo.Text;
        TextRenderer.DrawText(e.Graphics, text, combo.Font, e.Bounds,
            highlight ? Color.White : Current.InputText,
            TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter |
            TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
        e.DrawFocusRectangle();
    }

    private static bool IsMutedCaption(Color color)
    {
        // Only replace the greys used for captions. Leave other deliberate colours alone.
        return color == ThemePalette.Light.MutedText || color == Color.DimGray ||
            color == Color.FromArgb(75, 75, 85) || color == Color.FromArgb(95, 95, 105);
    }

    private static void ApplyButton(Button button, DesignerColors original)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.UseVisualStyleBackColor = false;
        bool dark = Current == ThemePalette.Dark;
        if (original.Fore == Current.Accent)
            button.FlatAppearance.BorderColor = Current.AccentOnPanel;

        // Disabled flat buttons draw dark text even when ForeColor is white.
        if (!button.Enabled && (dark || original.Back == Current.Accent))
        {
            button.BackColor = dark ? Current.MutedText : Current.Border;
            button.ForeColor = Color.Black;
            return;
        }

        if (original.Back == Current.Accent)
        {
            button.BackColor = Current.Accent;
            button.ForeColor = Color.White;
            return;
        }

        button.BackColor = !dark && original.Back == Current.WindowBack ? Current.WindowBack : Current.ButtonBack;
        button.ForeColor = !dark && original.Fore == Current.Accent ? Current.Accent : Current.ButtonText;
        button.FlatAppearance.MouseOverBackColor = dark ? Color.FromArgb(76, 80, 91) : original.MouseOver;
        button.FlatAppearance.MouseDownBackColor = dark ? Current.InputBack : original.MouseDown;
    }

    private static void ApplyGrid(DataGridView grid)
    {
        // Lists inside a card get a quiet grey header, a soft selection and no stripes.
        bool inCard = grid.Name is "gradesGrid" or "assignmentsGrid";
        bool dark = Current == ThemePalette.Dark;
        grid.EnableHeadersVisualStyles = false;
        grid.BackgroundColor = Current.GridRowBack;
        grid.GridColor = inCard && !dark ? Color.FromArgb(235, 235, 239) : Current.Border;
        DataGridViewCellStyle header = grid.ColumnHeadersDefaultCellStyle;
        if (inCard)
        {
            header.BackColor = dark ? Current.GridAltRowBack : Current.WindowBack;
            header.ForeColor = dark ? Current.MutedText : Color.FromArgb(55, 55, 65);
        }
        else
        {
            header.BackColor = Current.GridHeaderBack;
            header.ForeColor = Current.GridHeaderText;
        }
        header.SelectionBackColor = header.BackColor;
        header.SelectionForeColor = header.ForeColor;

        // WinForms can return a copy of the default style. Assign it back after editing.
        DataGridViewCellStyle rows = grid.DefaultCellStyle;
        rows.BackColor = Current.GridRowBack;
        rows.ForeColor = Current.Text;
        rows.SelectionBackColor = inCard ? Current.SelectedDayBack : Current.Accent;
        rows.SelectionForeColor = inCard ? Current.Text : Color.White;
        grid.DefaultCellStyle = rows;
        grid.AlternatingRowsDefaultCellStyle.BackColor = inCard ? Current.GridRowBack : Current.GridAltRowBack;
        grid.Invalidate();
    }
}
