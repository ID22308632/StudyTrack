namespace StudyTrack.Forms;

partial class MainForm
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Release the resources used by this form.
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
    /// Required method for Designer support. Use the Designer to edit the layout.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        sidebarPanel = new Panel();
        appNameLabel = new Label();
        dashboardButton = new SidebarButton();
        assignmentsButton = new SidebarButton();
        calendarButton = new SidebarButton();
        coursesButton = new SidebarButton();
        gradesButton = new SidebarButton();
        studyTimerButton = new SidebarButton();
        settingsButton = new SidebarButton();
        contentPanel = new Panel();
        trayMenu = new ContextMenuStrip(components);
        openMenuItem = new ToolStripMenuItem();
        exitMenuItem = new ToolStripMenuItem();
        trayIcon = new NotifyIcon(components);
        reminderTimer = new System.Windows.Forms.Timer(components);
        sidebarPanel.SuspendLayout();
        trayMenu.SuspendLayout();
        SuspendLayout();
        //
        // sidebarPanel
        //
        sidebarPanel.AutoScroll = true;
        sidebarPanel.BackColor = Color.FromArgb(31, 31, 38);
        sidebarPanel.Controls.Add(settingsButton);
        sidebarPanel.Controls.Add(studyTimerButton);
        sidebarPanel.Controls.Add(gradesButton);
        sidebarPanel.Controls.Add(coursesButton);
        sidebarPanel.Controls.Add(calendarButton);
        sidebarPanel.Controls.Add(assignmentsButton);
        sidebarPanel.Controls.Add(dashboardButton);
        sidebarPanel.Controls.Add(appNameLabel);
        sidebarPanel.Dock = DockStyle.Left;
        sidebarPanel.Name = "sidebarPanel";
        sidebarPanel.Padding = new Padding(0, 0, 0, 16);
        sidebarPanel.Size = new Size(220, 711);
        sidebarPanel.TabIndex = 0;
        //
        // appNameLabel
        //
        appNameLabel.Dock = DockStyle.Top;
        appNameLabel.Font = new Font("Bahnschrift SemiBold", 20F, FontStyle.Regular, GraphicsUnit.Point);
        appNameLabel.ForeColor = Color.White;
        appNameLabel.Name = "appNameLabel";
        appNameLabel.Padding = new Padding(24, 0, 0, 0);
        appNameLabel.Size = new Size(220, 112);
        appNameLabel.TabIndex = 7;
        appNameLabel.Text = "StudyTrack";
        appNameLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // dashboardButton
        //
        dashboardButton.BackColor = Color.FromArgb(31, 31, 38);
        dashboardButton.Cursor = Cursors.Hand;
        dashboardButton.Dock = DockStyle.Top;
        dashboardButton.FlatAppearance.BorderSize = 0;
        dashboardButton.FlatStyle = FlatStyle.Flat;
        dashboardButton.Font = new Font("Bahnschrift", 11F, FontStyle.Regular, GraphicsUnit.Point);
        dashboardButton.ForeColor = Color.FromArgb(230, 230, 235);
        dashboardButton.Name = "dashboardButton";
        dashboardButton.IconGlyph = "\uECA5";
        dashboardButton.Padding = new Padding(56, 0, 0, 0);
        dashboardButton.Size = new Size(220, 52);
        dashboardButton.TabIndex = 0;
        dashboardButton.Text = "Dashboard";
        dashboardButton.TextAlign = ContentAlignment.MiddleLeft;
        dashboardButton.UseVisualStyleBackColor = false;
        dashboardButton.Click += DashboardButton_Click;
        //
        // assignmentsButton
        //
        assignmentsButton.BackColor = Color.FromArgb(31, 31, 38);
        assignmentsButton.Cursor = Cursors.Hand;
        assignmentsButton.Dock = DockStyle.Top;
        assignmentsButton.FlatAppearance.BorderSize = 0;
        assignmentsButton.FlatStyle = FlatStyle.Flat;
        assignmentsButton.Font = new Font("Bahnschrift", 11F, FontStyle.Regular, GraphicsUnit.Point);
        assignmentsButton.ForeColor = Color.FromArgb(230, 230, 235);
        assignmentsButton.Name = "assignmentsButton";
        assignmentsButton.IconGlyph = "\uE9D5";
        assignmentsButton.Padding = new Padding(56, 0, 0, 0);
        assignmentsButton.Size = new Size(220, 52);
        assignmentsButton.TabIndex = 1;
        assignmentsButton.Text = "Assignments";
        assignmentsButton.TextAlign = ContentAlignment.MiddleLeft;
        assignmentsButton.UseVisualStyleBackColor = false;
        assignmentsButton.Click += AssignmentsButton_Click;
        //
        // calendarButton
        //
        calendarButton.BackColor = Color.FromArgb(31, 31, 38);
        calendarButton.Cursor = Cursors.Hand;
        calendarButton.Dock = DockStyle.Top;
        calendarButton.FlatAppearance.BorderSize = 0;
        calendarButton.FlatStyle = FlatStyle.Flat;
        calendarButton.Font = new Font("Bahnschrift", 11F, FontStyle.Regular, GraphicsUnit.Point);
        calendarButton.ForeColor = Color.FromArgb(230, 230, 235);
        calendarButton.Name = "calendarButton";
        calendarButton.IconGlyph = "\uE787";
        calendarButton.Padding = new Padding(56, 0, 0, 0);
        calendarButton.Size = new Size(220, 52);
        calendarButton.TabIndex = 2;
        calendarButton.Text = "Calendar";
        calendarButton.TextAlign = ContentAlignment.MiddleLeft;
        calendarButton.UseVisualStyleBackColor = false;
        calendarButton.Click += CalendarButton_Click;
        //
        // coursesButton
        //
        coursesButton.BackColor = Color.FromArgb(31, 31, 38);
        coursesButton.Cursor = Cursors.Hand;
        coursesButton.Dock = DockStyle.Top;
        coursesButton.FlatAppearance.BorderSize = 0;
        coursesButton.FlatStyle = FlatStyle.Flat;
        coursesButton.Font = new Font("Bahnschrift", 11F, FontStyle.Regular, GraphicsUnit.Point);
        coursesButton.ForeColor = Color.FromArgb(230, 230, 235);
        coursesButton.Name = "coursesButton";
        coursesButton.IconGlyph = "\uE8F1";
        coursesButton.Padding = new Padding(56, 0, 0, 0);
        coursesButton.Size = new Size(220, 52);
        coursesButton.TabIndex = 3;
        coursesButton.Text = "Courses";
        coursesButton.TextAlign = ContentAlignment.MiddleLeft;
        coursesButton.UseVisualStyleBackColor = false;
        coursesButton.Click += CoursesButton_Click;
        //
        // gradesButton
        //
        gradesButton.BackColor = Color.FromArgb(31, 31, 38);
        gradesButton.Cursor = Cursors.Hand;
        gradesButton.Dock = DockStyle.Top;
        gradesButton.FlatAppearance.BorderSize = 0;
        gradesButton.FlatStyle = FlatStyle.Flat;
        gradesButton.Font = new Font("Bahnschrift", 11F, FontStyle.Regular, GraphicsUnit.Point);
        gradesButton.ForeColor = Color.FromArgb(230, 230, 235);
        gradesButton.Name = "gradesButton";
        gradesButton.IconGlyph = "\uE9F9";
        gradesButton.Padding = new Padding(56, 0, 0, 0);
        gradesButton.Size = new Size(220, 52);
        gradesButton.TabIndex = 4;
        gradesButton.Text = "Grades";
        gradesButton.TextAlign = ContentAlignment.MiddleLeft;
        gradesButton.UseVisualStyleBackColor = false;
        gradesButton.Click += GradesButton_Click;
        //
        // studyTimerButton
        //
        studyTimerButton.BackColor = Color.FromArgb(31, 31, 38);
        studyTimerButton.Cursor = Cursors.Hand;
        studyTimerButton.Dock = DockStyle.Top;
        studyTimerButton.FlatAppearance.BorderSize = 0;
        studyTimerButton.FlatStyle = FlatStyle.Flat;
        studyTimerButton.Font = new Font("Bahnschrift", 11F, FontStyle.Regular, GraphicsUnit.Point);
        studyTimerButton.ForeColor = Color.FromArgb(230, 230, 235);
        studyTimerButton.Name = "studyTimerButton";
        studyTimerButton.IconGlyph = "\uE916";
        studyTimerButton.Padding = new Padding(56, 0, 0, 0);
        studyTimerButton.Size = new Size(220, 52);
        studyTimerButton.TabIndex = 5;
        studyTimerButton.Text = "Study Timer";
        studyTimerButton.TextAlign = ContentAlignment.MiddleLeft;
        studyTimerButton.UseVisualStyleBackColor = false;
        studyTimerButton.Click += StudyTimerButton_Click;
        //
        // settingsButton
        //
        settingsButton.BackColor = Color.FromArgb(31, 31, 38);
        settingsButton.Cursor = Cursors.Hand;
        settingsButton.Dock = DockStyle.Top;
        settingsButton.FlatAppearance.BorderSize = 0;
        settingsButton.FlatStyle = FlatStyle.Flat;
        settingsButton.Font = new Font("Bahnschrift", 11F, FontStyle.Regular, GraphicsUnit.Point);
        settingsButton.ForeColor = Color.FromArgb(230, 230, 235);
        settingsButton.Name = "settingsButton";
        settingsButton.IconGlyph = "\uE713";
        settingsButton.Padding = new Padding(56, 0, 0, 0);
        settingsButton.Size = new Size(220, 52);
        settingsButton.TabIndex = 6;
        settingsButton.Text = "Settings";
        settingsButton.TextAlign = ContentAlignment.MiddleLeft;
        settingsButton.UseVisualStyleBackColor = false;
        settingsButton.Click += SettingsButton_Click;
        //
        // contentPanel
        //
        contentPanel.BackColor = Color.FromArgb(245, 245, 247);
        contentPanel.Dock = DockStyle.Fill;
        contentPanel.Name = "contentPanel";
        contentPanel.Size = new Size(964, 711);
        contentPanel.TabIndex = 1;
        //
        // trayMenu
        //
        trayMenu.Items.AddRange(new ToolStripItem[] { openMenuItem, exitMenuItem });
        trayMenu.Name = "trayMenu";
        openMenuItem.Name = "openMenuItem";
        openMenuItem.Text = "Open StudyTrack";
        openMenuItem.Click += OpenStudyTrack_Click;
        exitMenuItem.Name = "exitMenuItem";
        exitMenuItem.Text = "Exit";
        exitMenuItem.Click += ExitMenuItem_Click;
        //
        // trayIcon
        //
        trayIcon.ContextMenuStrip = trayMenu;
        trayIcon.Text = "StudyTrack";
        trayIcon.DoubleClick += OpenStudyTrack_Click;
        trayIcon.BalloonTipClicked += TrayIcon_BalloonTipClicked;
        //
        // reminderTimer
        //
        reminderTimer.Interval = 5000;
        reminderTimer.Tick += ReminderTimer_Tick;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 245, 247);
        Controls.Add(contentPanel);
        Controls.Add(sidebarPanel);
        Font = new Font("Segoe UI Variable Text", 10F, FontStyle.Regular, GraphicsUnit.Point);
        MinimumSize = new Size(1000, 650);
        Name = "MainForm";
        Size = new Size(1200, 750);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "StudyTrack";
        FormClosed += MainForm_FormClosed;
        Shown += MainForm_Shown;
        Resize += MainForm_Resize;
        sidebarPanel.ResumeLayout(false);
        trayMenu.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Panel sidebarPanel;
    private Label appNameLabel;
    private SidebarButton dashboardButton;
    private SidebarButton assignmentsButton;
    private SidebarButton calendarButton;
    private SidebarButton coursesButton;
    private SidebarButton gradesButton;
    private SidebarButton studyTimerButton;
    private SidebarButton settingsButton;
    private Panel contentPanel;
    private ContextMenuStrip trayMenu;
    private ToolStripMenuItem openMenuItem;
    private ToolStripMenuItem exitMenuItem;
    private NotifyIcon trayIcon;
    private System.Windows.Forms.Timer reminderTimer;
}
