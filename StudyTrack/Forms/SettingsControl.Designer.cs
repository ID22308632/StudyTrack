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
        mainLayout.SuspendLayout();
        remindersGroup.SuspendLayout();
        remindersLayout.SuspendLayout();
        savePanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)hoursNumeric).BeginInit();
        SuspendLayout();
        // mainLayout: the last row is reserved for later settings sections.
        mainLayout.ColumnCount = 1;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainLayout.RowCount = 3;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 212F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.Margin = new Padding(0);
        mainLayout.Name = "mainLayout";
        mainLayout.Controls.Add(titleLabel, 0, 0);
        mainLayout.Controls.Add(remindersGroup, 0, 1);
        // titleLabel
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Margin = new Padding(0);
        titleLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(139, 30, 63);
        titleLabel.Name = "titleLabel";
        titleLabel.Text = "Settings";
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // remindersGroup
        remindersGroup.Dock = DockStyle.Fill;
        remindersGroup.BackColor = Color.White;
        remindersGroup.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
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
        remindersCheckBox.Font = new Font("Segoe UI", 9F);
        remindersCheckBox.Name = "remindersCheckBox";
        remindersCheckBox.Text = "Enable deadline reminders";
        remindersCheckBox.Checked = true;
        remindersCheckBox.TabIndex = 0;
        remindersCheckBox.CheckedChanged += ReminderSetting_Changed;
        // hoursLabel
        hoursLabel.Dock = DockStyle.Fill;
        hoursLabel.Font = new Font("Segoe UI", 9F);
        hoursLabel.TextAlign = ContentAlignment.MiddleLeft;
        hoursLabel.Name = "hoursLabel";
        hoursLabel.Text = "Remind me this many hours before the deadline";
        // hoursNumeric
        hoursNumeric.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        hoursNumeric.Font = new Font("Segoe UI", 9F);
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
        saveButton.BackColor = Color.FromArgb(139, 30, 63);
        saveButton.ForeColor = Color.White;
        saveButton.FlatStyle = FlatStyle.Flat;
        saveButton.FlatAppearance.BorderSize = 0;
        saveButton.UseVisualStyleBackColor = false;
        saveButton.Cursor = Cursors.Hand;
        saveButton.Font = new Font("Segoe UI", 9F);
        saveButton.Name = "saveButton";
        saveButton.Text = "Save";
        saveButton.Size = new Size(90, 32);
        saveButton.TabIndex = 2;
        saveButton.Click += SaveButton_Click;
        testNotificationButton.BackColor = Color.White;
        testNotificationButton.ForeColor = Color.FromArgb(139, 30, 63);
        testNotificationButton.FlatStyle = FlatStyle.Flat;
        testNotificationButton.FlatAppearance.BorderColor = Color.FromArgb(139, 30, 63);
        testNotificationButton.UseVisualStyleBackColor = false;
        testNotificationButton.Cursor = Cursors.Hand;
        testNotificationButton.Font = new Font("Segoe UI", 9F);
        testNotificationButton.Name = "testNotificationButton";
        testNotificationButton.Text = "Send test notification";
        testNotificationButton.Size = new Size(168, 32);
        testNotificationButton.TabIndex = 3;
        testNotificationButton.Click += TestNotificationButton_Click;
        savedLabel.AutoSize = true;
        savedLabel.Margin = new Padding(12, 10, 0, 0);
        savedLabel.Font = new Font("Segoe UI", 9F);
        savedLabel.ForeColor = Color.FromArgb(139, 30, 63);
        savedLabel.Name = "savedLabel";
        savedLabel.Text = "Settings saved";
        savedLabel.Visible = false;
        // SettingsControl
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 245, 247);
        Controls.Add(mainLayout);
        Font = new Font("Segoe UI", 9F);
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
}
