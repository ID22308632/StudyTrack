namespace StudyTrack.Forms;

partial class SettingsControl
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support. Use the Designer to edit controls.
    /// </summary>
    private void InitializeComponent()
    {
        mainLayout = new TableLayoutPanel();
        titleLabel = new Label();
        remindersCard = new CardPanel();
        remindersLayout = new TableLayoutPanel();
        remindersHeaderPanel = new Panel();
        remindersTitleLabel = new Label();
        remindersIcon = new IconBadge();
        remindersTextPanel = new Panel();
        remindersDetailLabel = new Label();
        remindersNameLabel = new Label();
        remindersCheckBox = new ToggleSwitch();
        hoursTextPanel = new Panel();
        hoursDetailLabel = new Label();
        hoursLabel = new Label();
        hoursNumeric = new NumericUpDown();
        savePanel = new FlowLayoutPanel();
        saveButton = new Button();
        testNotificationButton = new Button();
        savedLabel = new Label();
        dataCard = new CardPanel();
        restoreButton = new ActionRow();
        backupButton = new ActionRow();
        importButton = new ActionRow();
        exportButton = new ActionRow();
        dataHeaderPanel = new Panel();
        dataTitleLabel = new Label();
        dataIcon = new IconBadge();
        appearanceCard = new CardPanel();
        appearanceLayout = new TableLayoutPanel();
        themeTextPanel = new Panel();
        themeDetailLabel = new Label();
        themeLabel = new Label();
        themeComboBox = new ComboBox();
        appearanceHeaderPanel = new Panel();
        appearanceTitleLabel = new Label();
        appearanceIcon = new IconBadge();
        mainLayout.SuspendLayout();
        remindersCard.SuspendLayout();
        remindersLayout.SuspendLayout();
        remindersHeaderPanel.SuspendLayout();
        remindersTextPanel.SuspendLayout();
        hoursTextPanel.SuspendLayout();
        savePanel.SuspendLayout();
        dataCard.SuspendLayout();
        dataHeaderPanel.SuspendLayout();
        appearanceCard.SuspendLayout();
        appearanceLayout.SuspendLayout();
        themeTextPanel.SuspendLayout();
        appearanceHeaderPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)hoursNumeric).BeginInit();
        SuspendLayout();
        //
        // mainLayout: the page scrolls when the window is too short for all three cards.
        //
        mainLayout.ColumnCount = 1;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainLayout.Controls.Add(titleLabel, 0, 0);
        mainLayout.Controls.Add(remindersCard, 0, 1);
        mainLayout.Controls.Add(dataCard, 0, 2);
        mainLayout.Controls.Add(appearanceCard, 0, 3);
        mainLayout.Dock = DockStyle.Top;
        mainLayout.Margin = new Padding(0);
        mainLayout.Name = "mainLayout";
        mainLayout.RowCount = 4;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 230F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 276F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 120F));
        mainLayout.Size = new Size(836, 682);
        mainLayout.TabIndex = 0;
        //
        // titleLabel
        //
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Font = new Font("Bahnschrift SemiBold", 24F, FontStyle.Regular, GraphicsUnit.Point);
        titleLabel.ForeColor = Color.FromArgb(15, 118, 110);
        titleLabel.Margin = new Padding(0);
        titleLabel.Name = "titleLabel";
        titleLabel.Text = "Settings";
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // remindersCard
        //
        remindersCard.BackColor = Color.White;
        remindersCard.Controls.Add(remindersLayout);
        remindersCard.Dock = DockStyle.Fill;
        remindersCard.Margin = new Padding(0, 0, 0, 12);
        remindersCard.Name = "remindersCard";
        remindersCard.Padding = new Padding(20, 6, 20, 10);
        remindersCard.TabIndex = 0;
        //
        // remindersLayout: a heading, two settings with descriptions, then the buttons.
        //
        remindersLayout.ColumnCount = 2;
        remindersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        remindersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
        remindersLayout.Controls.Add(remindersHeaderPanel, 0, 0);
        remindersLayout.SetColumnSpan(remindersHeaderPanel, 2);
        remindersLayout.Controls.Add(remindersTextPanel, 0, 1);
        remindersLayout.Controls.Add(remindersCheckBox, 1, 1);
        remindersLayout.Controls.Add(hoursTextPanel, 0, 2);
        remindersLayout.Controls.Add(hoursNumeric, 1, 2);
        remindersLayout.Controls.Add(savePanel, 0, 3);
        remindersLayout.SetColumnSpan(savePanel, 2);
        remindersLayout.Dock = DockStyle.Fill;
        remindersLayout.Margin = new Padding(0);
        remindersLayout.Name = "remindersLayout";
        remindersLayout.RowCount = 4;
        remindersLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        remindersLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        remindersLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        remindersLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        remindersLayout.TabIndex = 0;
        //
        // remindersHeaderPanel
        //
        remindersHeaderPanel.Controls.Add(remindersTitleLabel);
        remindersHeaderPanel.Controls.Add(remindersIcon);
        remindersHeaderPanel.Dock = DockStyle.Fill;
        remindersHeaderPanel.Margin = new Padding(0);
        remindersHeaderPanel.Name = "remindersHeaderPanel";
        remindersHeaderPanel.TabIndex = 0;
        //
        // remindersIcon
        //
        remindersIcon.Dock = DockStyle.Left;
        remindersIcon.Glyph = "";
        remindersIcon.Name = "remindersIcon";
        remindersIcon.Size = new Size(34, 46);
        remindersIcon.TabIndex = 0;
        //
        // remindersTitleLabel
        //
        remindersTitleLabel.Dock = DockStyle.Fill;
        remindersTitleLabel.Font = new Font("Bahnschrift SemiBold", 12F, FontStyle.Regular, GraphicsUnit.Point);
        remindersTitleLabel.ForeColor = Color.FromArgb(31, 41, 55);
        remindersTitleLabel.Name = "remindersTitleLabel";
        remindersTitleLabel.Padding = new Padding(8, 0, 0, 0);
        remindersTitleLabel.TabIndex = 1;
        remindersTitleLabel.Text = "Reminders";
        remindersTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // remindersTextPanel
        //
        remindersTextPanel.Controls.Add(remindersDetailLabel);
        remindersTextPanel.Controls.Add(remindersNameLabel);
        remindersTextPanel.Dock = DockStyle.Fill;
        remindersTextPanel.Margin = new Padding(0);
        remindersTextPanel.Name = "remindersTextPanel";
        remindersTextPanel.Padding = new Padding(0, 5, 0, 0);
        remindersTextPanel.TabIndex = 1;
        //
        // remindersNameLabel
        //
        remindersNameLabel.Dock = DockStyle.Top;
        remindersNameLabel.ForeColor = Color.FromArgb(31, 41, 55);
        remindersNameLabel.Name = "remindersNameLabel";
        remindersNameLabel.Size = new Size(600, 22);
        remindersNameLabel.TextAlign = ContentAlignment.BottomLeft;
        remindersNameLabel.TabIndex = 0;
        remindersNameLabel.Text = "Deadline reminders";
        //
        // remindersDetailLabel
        //
        remindersDetailLabel.AutoEllipsis = true;
        remindersDetailLabel.Dock = DockStyle.Top;
        remindersDetailLabel.Font = new Font("Segoe UI Variable Text", 9F);
        remindersDetailLabel.ForeColor = Color.FromArgb(90, 90, 100);
        remindersDetailLabel.Name = "remindersDetailLabel";
        remindersDetailLabel.Size = new Size(600, 20);
        remindersDetailLabel.TabIndex = 1;
        remindersDetailLabel.Text = "A pop-up before an assignment is due, and another when the due time arrives";
        //
        // remindersCheckBox
        //
        remindersCheckBox.AccessibleName = "Deadline reminders";
        remindersCheckBox.Anchor = AnchorStyles.Right;
        remindersCheckBox.Checked = true;
        remindersCheckBox.CheckState = CheckState.Checked;
        remindersCheckBox.Margin = new Padding(0);
        remindersCheckBox.Name = "remindersCheckBox";
        remindersCheckBox.Size = new Size(48, 28);
        remindersCheckBox.TabIndex = 0;
        remindersCheckBox.Text = "Enable deadline reminders";
        remindersCheckBox.CheckedChanged += ReminderSetting_Changed;
        //
        // hoursTextPanel
        //
        hoursTextPanel.Controls.Add(hoursDetailLabel);
        hoursTextPanel.Controls.Add(hoursLabel);
        hoursTextPanel.Dock = DockStyle.Fill;
        hoursTextPanel.Margin = new Padding(0);
        hoursTextPanel.Name = "hoursTextPanel";
        hoursTextPanel.Padding = new Padding(0, 5, 0, 0);
        hoursTextPanel.TabIndex = 2;
        //
        // hoursLabel
        //
        hoursLabel.Dock = DockStyle.Top;
        hoursLabel.ForeColor = Color.FromArgb(31, 41, 55);
        hoursLabel.Name = "hoursLabel";
        hoursLabel.Size = new Size(600, 22);
        hoursLabel.TextAlign = ContentAlignment.BottomLeft;
        hoursLabel.TabIndex = 0;
        hoursLabel.Text = "Remind me before";
        //
        // hoursDetailLabel
        //
        hoursDetailLabel.AutoEllipsis = true;
        hoursDetailLabel.Dock = DockStyle.Top;
        hoursDetailLabel.Font = new Font("Segoe UI Variable Text", 9F);
        hoursDetailLabel.ForeColor = Color.FromArgb(90, 90, 100);
        hoursDetailLabel.Name = "hoursDetailLabel";
        hoursDetailLabel.Size = new Size(600, 20);
        hoursDetailLabel.TabIndex = 1;
        hoursDetailLabel.Text = "How many hours before the deadline the first pop-up appears";
        //
        // hoursNumeric
        //
        hoursNumeric.AccessibleName = "Hours before the deadline";
        hoursNumeric.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        hoursNumeric.Margin = new Padding(12, 0, 0, 0);
        hoursNumeric.Maximum = 168M;
        hoursNumeric.Minimum = 1M;
        hoursNumeric.Name = "hoursNumeric";
        hoursNumeric.TabIndex = 1;
        hoursNumeric.Value = 24M;
        hoursNumeric.ValueChanged += ReminderSetting_Changed;
        //
        // savePanel
        //
        savePanel.Controls.Add(saveButton);
        savePanel.Controls.Add(testNotificationButton);
        savePanel.Controls.Add(savedLabel);
        savePanel.Dock = DockStyle.Fill;
        savePanel.Margin = new Padding(0, 10, 0, 0);
        savePanel.Name = "savePanel";
        savePanel.TabIndex = 2;
        savePanel.WrapContents = false;
        //
        // saveButton
        //
        saveButton.BackColor = Color.FromArgb(15, 118, 110);
        saveButton.Cursor = Cursors.Hand;
        saveButton.FlatAppearance.BorderSize = 0;
        saveButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(17, 94, 89);
        saveButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 138, 128);
        saveButton.FlatStyle = FlatStyle.Flat;
        saveButton.ForeColor = Color.White;
        saveButton.Margin = new Padding(0, 0, 8, 0);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(90, 34);
        saveButton.TabIndex = 0;
        saveButton.Text = "Save";
        saveButton.UseVisualStyleBackColor = false;
        saveButton.Click += SaveButton_Click;
        //
        // testNotificationButton
        //
        testNotificationButton.BackColor = Color.FromArgb(245, 245, 247);
        testNotificationButton.Cursor = Cursors.Hand;
        testNotificationButton.FlatAppearance.BorderSize = 0;
        testNotificationButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 220, 227);
        testNotificationButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(231, 231, 235);
        testNotificationButton.FlatStyle = FlatStyle.Flat;
        testNotificationButton.ForeColor = Color.FromArgb(54, 54, 63);
        testNotificationButton.Margin = new Padding(0);
        testNotificationButton.Name = "testNotificationButton";
        testNotificationButton.Size = new Size(176, 34);
        testNotificationButton.TabIndex = 1;
        testNotificationButton.Text = "Send test notification";
        testNotificationButton.UseVisualStyleBackColor = false;
        testNotificationButton.Click += TestNotificationButton_Click;
        //
        // savedLabel
        //
        savedLabel.AutoSize = true;
        savedLabel.ForeColor = Color.FromArgb(15, 118, 110);
        savedLabel.Margin = new Padding(12, 8, 0, 0);
        savedLabel.Name = "savedLabel";
        savedLabel.TabIndex = 2;
        savedLabel.Text = "Settings saved";
        savedLabel.Visible = false;
        //
        // dataCard: one row per file action, like Windows Settings.
        //
        dataCard.BackColor = Color.White;
        dataCard.Controls.Add(restoreButton);
        dataCard.Controls.Add(backupButton);
        dataCard.Controls.Add(importButton);
        dataCard.Controls.Add(exportButton);
        dataCard.Controls.Add(dataHeaderPanel);
        dataCard.Dock = DockStyle.Fill;
        dataCard.Margin = new Padding(0, 0, 0, 12);
        dataCard.Name = "dataCard";
        dataCard.Padding = new Padding(12, 6, 12, 8);
        dataCard.TabIndex = 1;
        //
        // dataHeaderPanel
        //
        dataHeaderPanel.Controls.Add(dataTitleLabel);
        dataHeaderPanel.Controls.Add(dataIcon);
        dataHeaderPanel.Dock = DockStyle.Top;
        dataHeaderPanel.Name = "dataHeaderPanel";
        dataHeaderPanel.Padding = new Padding(8, 0, 0, 0);
        dataHeaderPanel.Size = new Size(800, 44);
        dataHeaderPanel.TabIndex = 0;
        //
        // dataIcon
        //
        dataIcon.Dock = DockStyle.Left;
        dataIcon.Glyph = "";
        dataIcon.Name = "dataIcon";
        dataIcon.Size = new Size(34, 46);
        dataIcon.TabIndex = 0;
        //
        // dataTitleLabel
        //
        dataTitleLabel.Dock = DockStyle.Fill;
        dataTitleLabel.Font = new Font("Bahnschrift SemiBold", 12F, FontStyle.Regular, GraphicsUnit.Point);
        dataTitleLabel.ForeColor = Color.FromArgb(31, 41, 55);
        dataTitleLabel.Name = "dataTitleLabel";
        dataTitleLabel.Padding = new Padding(8, 0, 0, 0);
        dataTitleLabel.TabIndex = 1;
        dataTitleLabel.Text = "Your data";
        dataTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // exportButton
        //
        exportButton.Description = "Save all assignments as a spreadsheet file";
        exportButton.Dock = DockStyle.Top;
        exportButton.Glyph = "";
        exportButton.Name = "exportButton";
        exportButton.Size = new Size(800, 52);
        exportButton.TabIndex = 0;
        exportButton.Text = "Export assignments to CSV";
        exportButton.Click += ExportButton_Click;
        //
        // importButton
        //
        importButton.Description = "Add assignments from a CSV file; duplicates are skipped";
        importButton.Dock = DockStyle.Top;
        importButton.Glyph = "";
        importButton.Name = "importButton";
        importButton.Size = new Size(800, 52);
        importButton.TabIndex = 1;
        importButton.Text = "Import assignments from CSV";
        importButton.Click += ImportButton_Click;
        //
        // backupButton
        //
        backupButton.Description = "Save a copy of all your StudyTrack data";
        backupButton.Dock = DockStyle.Top;
        backupButton.Glyph = "";
        backupButton.Name = "backupButton";
        backupButton.Size = new Size(800, 52);
        backupButton.TabIndex = 2;
        backupButton.Text = "Back up database";
        backupButton.Click += BackupButton_Click;
        //
        // restoreButton
        //
        restoreButton.Description = "Replace all current data with a backup, then restart";
        restoreButton.Dock = DockStyle.Top;
        restoreButton.Glyph = "";
        restoreButton.Name = "restoreButton";
        restoreButton.Size = new Size(800, 52);
        restoreButton.TabIndex = 3;
        restoreButton.Text = "Restore database";
        restoreButton.Tone = StudyTrack.Helpers.Tone.Danger;
        restoreButton.Click += RestoreButton_Click;
        //
        // appearanceCard
        //
        appearanceCard.BackColor = Color.White;
        appearanceCard.Controls.Add(appearanceLayout);
        appearanceCard.Dock = DockStyle.Fill;
        appearanceCard.Margin = new Padding(0);
        appearanceCard.Name = "appearanceCard";
        appearanceCard.Padding = new Padding(20, 6, 20, 8);
        appearanceCard.TabIndex = 2;
        //
        // appearanceLayout
        //
        appearanceLayout.ColumnCount = 2;
        appearanceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        appearanceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
        appearanceLayout.Controls.Add(appearanceHeaderPanel, 0, 0);
        appearanceLayout.SetColumnSpan(appearanceHeaderPanel, 2);
        appearanceLayout.Controls.Add(themeTextPanel, 0, 1);
        appearanceLayout.Controls.Add(themeComboBox, 1, 1);
        appearanceLayout.Dock = DockStyle.Fill;
        appearanceLayout.Margin = new Padding(0);
        appearanceLayout.Name = "appearanceLayout";
        appearanceLayout.RowCount = 2;
        appearanceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        appearanceLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        appearanceLayout.TabIndex = 0;
        //
        // appearanceHeaderPanel
        //
        appearanceHeaderPanel.Controls.Add(appearanceTitleLabel);
        appearanceHeaderPanel.Controls.Add(appearanceIcon);
        appearanceHeaderPanel.Dock = DockStyle.Fill;
        appearanceHeaderPanel.Margin = new Padding(0);
        appearanceHeaderPanel.Name = "appearanceHeaderPanel";
        appearanceHeaderPanel.TabIndex = 0;
        //
        // appearanceIcon
        //
        appearanceIcon.Dock = DockStyle.Left;
        appearanceIcon.Glyph = "";
        appearanceIcon.Name = "appearanceIcon";
        appearanceIcon.Size = new Size(34, 46);
        appearanceIcon.TabIndex = 0;
        //
        // appearanceTitleLabel
        //
        appearanceTitleLabel.Dock = DockStyle.Fill;
        appearanceTitleLabel.Font = new Font("Bahnschrift SemiBold", 12F, FontStyle.Regular, GraphicsUnit.Point);
        appearanceTitleLabel.ForeColor = Color.FromArgb(31, 41, 55);
        appearanceTitleLabel.Name = "appearanceTitleLabel";
        appearanceTitleLabel.Padding = new Padding(8, 0, 0, 0);
        appearanceTitleLabel.TabIndex = 1;
        appearanceTitleLabel.Text = "Appearance";
        appearanceTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // themeTextPanel
        //
        themeTextPanel.Controls.Add(themeDetailLabel);
        themeTextPanel.Controls.Add(themeLabel);
        themeTextPanel.Dock = DockStyle.Fill;
        themeTextPanel.Margin = new Padding(0);
        themeTextPanel.Name = "themeTextPanel";
        themeTextPanel.Padding = new Padding(0, 5, 0, 0);
        themeTextPanel.TabIndex = 1;
        //
        // themeLabel
        //
        themeLabel.Dock = DockStyle.Top;
        themeLabel.ForeColor = Color.FromArgb(31, 41, 55);
        themeLabel.Name = "themeLabel";
        themeLabel.Size = new Size(600, 22);
        themeLabel.TextAlign = ContentAlignment.BottomLeft;
        themeLabel.TabIndex = 0;
        themeLabel.Text = "Theme";
        //
        // themeDetailLabel
        //
        themeDetailLabel.AutoEllipsis = true;
        themeDetailLabel.Dock = DockStyle.Top;
        themeDetailLabel.Font = new Font("Segoe UI Variable Text", 9F);
        themeDetailLabel.ForeColor = Color.FromArgb(90, 90, 100);
        themeDetailLabel.Name = "themeDetailLabel";
        themeDetailLabel.Size = new Size(600, 20);
        themeDetailLabel.TabIndex = 1;
        themeDetailLabel.Text = "Light or Dark colours for the whole app";
        //
        // themeComboBox
        //
        themeComboBox.AccessibleName = "Theme";
        themeComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        themeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        themeComboBox.Items.AddRange(new object[] { "Light", "Dark" });
        themeComboBox.Margin = new Padding(12, 0, 0, 0);
        themeComboBox.Name = "themeComboBox";
        themeComboBox.TabIndex = 0;
        themeComboBox.SelectedIndexChanged += ThemeComboBox_SelectedIndexChanged;
        //
        // SettingsControl
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        AutoScroll = true;
        BackColor = Color.FromArgb(245, 245, 247);
        Controls.Add(mainLayout);
        Font = new Font("Segoe UI Variable Text", 10F);
        ForeColor = Color.FromArgb(31, 41, 55);
        Name = "SettingsControl";
        Padding = new Padding(32);
        Size = new Size(900, 650);
        Load += SettingsControl_Load;
        VisibleChanged += SettingsControl_VisibleChanged;
        ((System.ComponentModel.ISupportInitialize)hoursNumeric).EndInit();
        appearanceHeaderPanel.ResumeLayout(false);
        themeTextPanel.ResumeLayout(false);
        appearanceLayout.ResumeLayout(false);
        appearanceCard.ResumeLayout(false);
        dataHeaderPanel.ResumeLayout(false);
        dataCard.ResumeLayout(false);
        savePanel.ResumeLayout(false);
        savePanel.PerformLayout();
        hoursTextPanel.ResumeLayout(false);
        remindersTextPanel.ResumeLayout(false);
        remindersHeaderPanel.ResumeLayout(false);
        remindersLayout.ResumeLayout(false);
        remindersCard.ResumeLayout(false);
        mainLayout.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel mainLayout;
    private Label titleLabel;
    private CardPanel remindersCard;
    private TableLayoutPanel remindersLayout;
    private Panel remindersHeaderPanel;
    private IconBadge remindersIcon;
    private Label remindersTitleLabel;
    private Panel remindersTextPanel;
    private Label remindersNameLabel;
    private Label remindersDetailLabel;
    private ToggleSwitch remindersCheckBox;
    private Panel hoursTextPanel;
    private Label hoursLabel;
    private Label hoursDetailLabel;
    private NumericUpDown hoursNumeric;
    private FlowLayoutPanel savePanel;
    private Button saveButton;
    private Button testNotificationButton;
    private Label savedLabel;
    private CardPanel dataCard;
    private Panel dataHeaderPanel;
    private IconBadge dataIcon;
    private Label dataTitleLabel;
    private ActionRow exportButton;
    private ActionRow importButton;
    private ActionRow backupButton;
    private ActionRow restoreButton;
    private CardPanel appearanceCard;
    private TableLayoutPanel appearanceLayout;
    private Panel appearanceHeaderPanel;
    private IconBadge appearanceIcon;
    private Label appearanceTitleLabel;
    private Panel themeTextPanel;
    private Label themeLabel;
    private Label themeDetailLabel;
    private ComboBox themeComboBox;
}
