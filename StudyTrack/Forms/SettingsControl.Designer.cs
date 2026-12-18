namespace StudyTrack.Forms;

partial class SettingsControl
{
    private System.ComponentModel.IContainer components = null;
    private Label titleLabel;

    /// <summary>
    /// Release the resources used by this control.
    /// </summary>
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
        components = new System.ComponentModel.Container();
        mainLayout = new TableLayoutPanel();
        titleLabel = new Label();
        remindersGroup = new GroupBox();
        remindersLayout = new TableLayoutPanel();
        remindersCheckBox = new CheckBox();
        hoursLabel = new Label();
        hoursNumeric = new NumericUpDown();
        savePanel = new FlowLayoutPanel();
        saveButton = new Button();
        testNotificationButton = new Button();
        savedLabel = new Label();
        dataGroup = new GroupBox();
        dataLayout = new TableLayoutPanel();
        exportButton = new Button();
        importButton = new Button();
        backupButton = new Button();
        restoreButton = new Button();
        appearanceGroup = new GroupBox();
        appearanceLayout = new TableLayoutPanel();
        themeLabel = new Label();
        themeComboBox = new ComboBox();
        mainLayout.SuspendLayout();
        remindersGroup.SuspendLayout();
        remindersLayout.SuspendLayout();
        savePanel.SuspendLayout();
        dataGroup.SuspendLayout();
        dataLayout.SuspendLayout();
        appearanceGroup.SuspendLayout();
        appearanceLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)hoursNumeric).BeginInit();
        SuspendLayout();
        // mainLayout
        mainLayout.ColumnCount = 1;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainLayout.RowCount = 4;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 212F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 164F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 116F));
        mainLayout.Dock = DockStyle.Top;
        mainLayout.Height = 556;
        mainLayout.Margin = new Padding(0);
        mainLayout.Name = "mainLayout";
        mainLayout.Controls.Add(titleLabel, 0, 0);
        mainLayout.Controls.Add(remindersGroup, 0, 1);
        mainLayout.Controls.Add(dataGroup, 0, 2);
        mainLayout.Controls.Add(appearanceGroup, 0, 3);
        // titleLabel
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Margin = new Padding(0);
        titleLabel.Font = new Font("Bahnschrift SemiBold", 24F, FontStyle.Regular, GraphicsUnit.Point);
        titleLabel.ForeColor = Color.FromArgb(15, 118, 110);
        titleLabel.Name = "titleLabel";
        titleLabel.Text = "Settings";
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // remindersGroup
        remindersGroup.Dock = DockStyle.Fill;
        remindersGroup.BackColor = Color.White;
        remindersGroup.Font = new Font("Bahnschrift SemiBold", 11F, FontStyle.Regular, GraphicsUnit.Point);
        remindersGroup.Margin = new Padding(0);
        remindersGroup.Padding = new Padding(16);
        remindersGroup.Name = "remindersGroup";
        remindersGroup.Text = "Reminders";
        remindersGroup.Controls.Add(remindersLayout);
        remindersLayout.Dock = DockStyle.Fill;
        remindersLayout.Margin = new Padding(0);
        remindersLayout.ColumnCount = 2;
        remindersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75F));
        remindersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        remindersLayout.RowCount = 3;
        remindersLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        remindersLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
        remindersLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        remindersLayout.Controls.Add(remindersCheckBox, 0, 0);
        remindersLayout.SetColumnSpan(remindersCheckBox, 2);
        remindersLayout.Controls.Add(hoursLabel, 0, 1);
        remindersLayout.Controls.Add(hoursNumeric, 1, 1);
        remindersLayout.Controls.Add(savePanel, 0, 2);
        remindersLayout.SetColumnSpan(savePanel, 2);
        // remindersCheckBox
        remindersCheckBox.Dock = DockStyle.Fill;
        remindersCheckBox.Font = new Font("Segoe UI Variable Text", 10F);
        remindersCheckBox.Name = "remindersCheckBox";
        remindersCheckBox.Text = "Enable deadline reminders";
        remindersCheckBox.Checked = true;
        remindersCheckBox.TabIndex = 0;
        remindersCheckBox.CheckedChanged += ReminderSetting_Changed;
        // hoursLabel
        hoursLabel.Dock = DockStyle.Fill;
        hoursLabel.Font = new Font("Segoe UI Variable Text", 10F);
        hoursLabel.TextAlign = ContentAlignment.MiddleLeft;
        hoursLabel.Name = "hoursLabel";
        hoursLabel.Text = "Remind me this many hours before the deadline";
        // hoursNumeric
        hoursNumeric.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        hoursNumeric.Font = new Font("Segoe UI Variable Text", 10F);
        hoursNumeric.Margin = new Padding(12, 4, 4, 4);
        hoursNumeric.Minimum = 1M;
        hoursNumeric.Maximum = 168M;
        hoursNumeric.Value = 24M;
        hoursNumeric.Name = "hoursNumeric";
        hoursNumeric.TabIndex = 1;
        hoursNumeric.ValueChanged += ReminderSetting_Changed;
        // savePanel
        savePanel.Dock = DockStyle.Fill;
        savePanel.Margin = new Padding(0, 8, 0, 0);
        savePanel.Name = "savePanel";
        savePanel.WrapContents = false;
        savePanel.Controls.Add(saveButton);
        savePanel.Controls.Add(testNotificationButton);
        savePanel.Controls.Add(savedLabel);
        saveButton.BackColor = Color.FromArgb(15, 118, 110);
        saveButton.ForeColor = Color.White;
        saveButton.FlatStyle = FlatStyle.Flat;
        saveButton.FlatAppearance.BorderSize = 0;
        saveButton.UseVisualStyleBackColor = false;
        saveButton.Cursor = Cursors.Hand;
        saveButton.Font = new Font("Segoe UI Variable Text", 10F);
        saveButton.Name = "saveButton";
        saveButton.Text = "Save";
        saveButton.Size = new Size(90, 32);
        saveButton.TabIndex = 2;
        saveButton.Click += SaveButton_Click;
        testNotificationButton.BackColor = Color.White;
        testNotificationButton.ForeColor = Color.FromArgb(15, 118, 110);
        testNotificationButton.FlatStyle = FlatStyle.Flat;
        testNotificationButton.FlatAppearance.BorderColor = Color.FromArgb(15, 118, 110);
        testNotificationButton.UseVisualStyleBackColor = false;
        testNotificationButton.Cursor = Cursors.Hand;
        testNotificationButton.Font = new Font("Segoe UI Variable Text", 10F);
        testNotificationButton.Name = "testNotificationButton";
        testNotificationButton.Text = "Send test notification";
        testNotificationButton.Size = new Size(168, 32);
        testNotificationButton.TabIndex = 3;
        testNotificationButton.Click += TestNotificationButton_Click;
        savedLabel.AutoSize = true;
        savedLabel.Margin = new Padding(12, 10, 0, 0);
        savedLabel.Font = new Font("Segoe UI Variable Text", 10F);
        savedLabel.ForeColor = Color.FromArgb(15, 118, 110);
        savedLabel.Name = "savedLabel";
        savedLabel.Text = "Settings saved";
        savedLabel.Visible = false;
        // dataGroup
        dataGroup.Dock = DockStyle.Fill;
        dataGroup.BackColor = Color.White;
        dataGroup.Font = new Font("Bahnschrift SemiBold", 11F, FontStyle.Regular, GraphicsUnit.Point);
        dataGroup.Margin = new Padding(0, 16, 0, 0);
        dataGroup.Padding = new Padding(16);
        dataGroup.Name = "dataGroup";
        dataGroup.TabIndex = 2;
        dataGroup.Text = "Data";
        dataGroup.Controls.Add(dataLayout);
        // dataLayout
        dataLayout.Dock = DockStyle.Fill;
        dataLayout.Name = "dataLayout";
        dataLayout.ColumnCount = 2;
        dataLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        dataLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        dataLayout.RowCount = 2;
        dataLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        dataLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        dataLayout.Controls.Add(exportButton, 0, 0);
        dataLayout.Controls.Add(importButton, 1, 0);
        dataLayout.Controls.Add(backupButton, 0, 1);
        dataLayout.Controls.Add(restoreButton, 1, 1);
        // exportButton
        exportButton.Dock = DockStyle.Fill;
        exportButton.Margin = new Padding(3, 6, 6, 6);
        exportButton.BackColor = Color.FromArgb(15, 118, 110);
        exportButton.ForeColor = Color.White;
        exportButton.FlatStyle = FlatStyle.Flat;
        exportButton.FlatAppearance.BorderSize = 0;
        exportButton.UseVisualStyleBackColor = false;
        exportButton.Cursor = Cursors.Hand;
        exportButton.Font = new Font("Segoe UI Variable Text", 10F);
        exportButton.Name = "exportButton";
        exportButton.Text = "Export assignments to CSV";
        exportButton.TabIndex = 0;
        exportButton.Click += ExportButton_Click;
        // importButton
        importButton.Dock = DockStyle.Fill;
        importButton.Margin = new Padding(6, 6, 3, 6);
        importButton.BackColor = Color.White;
        importButton.ForeColor = Color.FromArgb(15, 118, 110);
        importButton.FlatStyle = FlatStyle.Flat;
        importButton.FlatAppearance.BorderColor = Color.FromArgb(15, 118, 110);
        importButton.UseVisualStyleBackColor = false;
        importButton.Cursor = Cursors.Hand;
        importButton.Font = new Font("Segoe UI Variable Text", 10F);
        importButton.Name = "importButton";
        importButton.Text = "Import assignments from CSV";
        importButton.TabIndex = 1;
        importButton.Click += ImportButton_Click;
        // backupButton
        backupButton.Dock = DockStyle.Fill;
        backupButton.Margin = new Padding(3, 6, 6, 6);
        backupButton.BackColor = Color.FromArgb(15, 118, 110);
        backupButton.ForeColor = Color.White;
        backupButton.FlatStyle = FlatStyle.Flat;
        backupButton.FlatAppearance.BorderSize = 0;
        backupButton.UseVisualStyleBackColor = false;
        backupButton.Cursor = Cursors.Hand;
        backupButton.Font = new Font("Segoe UI Variable Text", 10F);
        backupButton.Name = "backupButton";
        backupButton.Text = "Backup database";
        backupButton.TabIndex = 2;
        backupButton.Click += BackupButton_Click;
        // restoreButton
        restoreButton.Dock = DockStyle.Fill;
        restoreButton.Margin = new Padding(6, 6, 3, 6);
        restoreButton.BackColor = Color.White;
        restoreButton.ForeColor = Color.FromArgb(15, 118, 110);
        restoreButton.FlatStyle = FlatStyle.Flat;
        restoreButton.FlatAppearance.BorderColor = Color.FromArgb(15, 118, 110);
        restoreButton.UseVisualStyleBackColor = false;
        restoreButton.Cursor = Cursors.Hand;
        restoreButton.Font = new Font("Segoe UI Variable Text", 10F);
        restoreButton.Name = "restoreButton";
        restoreButton.Text = "Restore database";
        restoreButton.TabIndex = 3;
        restoreButton.Click += RestoreButton_Click;
        // appearanceGroup
        appearanceGroup.Dock = DockStyle.Fill;
        appearanceGroup.BackColor = Color.White;
        appearanceGroup.Font = new Font("Bahnschrift SemiBold", 11F, FontStyle.Regular, GraphicsUnit.Point);
        appearanceGroup.Margin = new Padding(0, 16, 0, 0);
        appearanceGroup.Padding = new Padding(16);
        appearanceGroup.Name = "appearanceGroup";
        appearanceGroup.TabIndex = 3;
        appearanceGroup.Text = "Appearance";
        appearanceGroup.Controls.Add(appearanceLayout);
        // appearanceLayout
        appearanceLayout.Dock = DockStyle.Fill;
        appearanceLayout.Name = "appearanceLayout";
        appearanceLayout.ColumnCount = 2;
        appearanceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75F));
        appearanceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        appearanceLayout.RowCount = 1;
        appearanceLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        appearanceLayout.Controls.Add(themeLabel, 0, 0);
        appearanceLayout.Controls.Add(themeComboBox, 1, 0);
        // themeLabel
        themeLabel.Dock = DockStyle.Fill;
        themeLabel.Font = new Font("Segoe UI Variable Text", 10F);
        themeLabel.Name = "themeLabel";
        themeLabel.Text = "Theme";
        themeLabel.TextAlign = ContentAlignment.MiddleLeft;
        // themeComboBox
        themeComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        themeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        themeComboBox.Font = new Font("Segoe UI Variable Text", 10F);
        themeComboBox.Items.AddRange(new object[] { "Light", "Dark" });
        themeComboBox.Margin = new Padding(12, 4, 4, 4);
        themeComboBox.Name = "themeComboBox";
        themeComboBox.TabIndex = 0;
        themeComboBox.SelectedIndexChanged += ThemeComboBox_SelectedIndexChanged;
        // SettingsControl
        AutoScroll = true;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 245, 247);
        Controls.Add(mainLayout);
        Font = new Font("Segoe UI Variable Text", 10F);
        Name = "SettingsControl";
        Padding = new Padding(32);
        Size = new Size(900, 650);
        Load += SettingsControl_Load;
        VisibleChanged += SettingsControl_VisibleChanged;
        mainLayout.ResumeLayout(false);
        remindersGroup.ResumeLayout(false);
        remindersLayout.ResumeLayout(false);
        savePanel.ResumeLayout(false);
        savePanel.PerformLayout();
        dataGroup.ResumeLayout(false);
        dataLayout.ResumeLayout(false);
        appearanceGroup.ResumeLayout(false);
        appearanceLayout.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)hoursNumeric).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel mainLayout;
    private GroupBox remindersGroup;
    private TableLayoutPanel remindersLayout;
    private CheckBox remindersCheckBox;
    private Label hoursLabel;
    private NumericUpDown hoursNumeric;
    private FlowLayoutPanel savePanel;
    private Button saveButton;
    private Button testNotificationButton;
    private Label savedLabel;
    private GroupBox dataGroup;
    private TableLayoutPanel dataLayout;
    private Button exportButton;
    private Button importButton;
    private Button backupButton;
    private Button restoreButton;
    private GroupBox appearanceGroup;
    private TableLayoutPanel appearanceLayout;
    private Label themeLabel;
    private ComboBox themeComboBox;
}
