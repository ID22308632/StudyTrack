namespace StudyTrack.Forms;

partial class StudyTimerControl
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
        components = new System.ComponentModel.Container();
        mainLayout = new TableLayoutPanel();
        titleLabel = new Label();
        timerCard = new CardPanel();
        timerRing = new ProgressRing();
        messageLabel = new Label();
        buttonsLayout = new TableLayoutPanel();
        startButton = new Button();
        pauseButton = new Button();
        resetButton = new Button();
        lengthsLayout = new TableLayoutPanel();
        workLabel = new Label();
        workNumeric = new NumericUpDown();
        breakLabel = new Label();
        breakNumeric = new NumericUpDown();
        courseComboBox = new ComboBox();
        courseLabel = new Label();
        historyLayout = new TableLayoutPanel();
        todayCard = new CardPanel();
        todayValueLabel = new Label();
        todayLabel = new Label();
        todayIcon = new IconBadge();
        weekCard = new CardPanel();
        weekValueLabel = new Label();
        weekLabel = new Label();
        weekIcon = new IconBadge();
        historyCard = new CardPanel();
        sessionList = new BadgeList();
        historyLabel = new Label();
        countdownTimer = new System.Windows.Forms.Timer(components);
        mainLayout.SuspendLayout();
        timerCard.SuspendLayout();
        buttonsLayout.SuspendLayout();
        lengthsLayout.SuspendLayout();
        historyLayout.SuspendLayout();
        todayCard.SuspendLayout();
        weekCard.SuspendLayout();
        historyCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)workNumeric).BeginInit();
        ((System.ComponentModel.ISupportInitialize)breakNumeric).BeginInit();
        SuspendLayout();
        //
        // mainLayout
        //
        mainLayout.ColumnCount = 2;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        mainLayout.Controls.Add(titleLabel, 0, 0);
        mainLayout.SetColumnSpan(titleLabel, 2);
        mainLayout.Controls.Add(timerCard, 0, 1);
        mainLayout.Controls.Add(historyLayout, 1, 1);
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.Margin = new Padding(0);
        mainLayout.Name = "mainLayout";
        mainLayout.RowCount = 2;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        mainLayout.TabIndex = 0;
        //
        // titleLabel
        //
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Font = new Font("Bahnschrift SemiBold", 24F, FontStyle.Regular, GraphicsUnit.Point);
        titleLabel.ForeColor = Color.FromArgb(15, 118, 110);
        titleLabel.Margin = new Padding(0);
        titleLabel.Name = "titleLabel";
        titleLabel.Text = "Study Timer";
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // timerCard: the course, the ring, the buttons and the round lengths.
        //
        timerCard.BackColor = Color.White;
        timerCard.Controls.Add(timerRing);
        timerCard.Controls.Add(messageLabel);
        timerCard.Controls.Add(buttonsLayout);
        timerCard.Controls.Add(lengthsLayout);
        timerCard.Controls.Add(courseComboBox);
        timerCard.Controls.Add(courseLabel);
        timerCard.Dock = DockStyle.Fill;
        timerCard.Margin = new Padding(0, 0, 16, 0);
        timerCard.Name = "timerCard";
        timerCard.Padding = new Padding(18, 12, 18, 12);
        timerCard.TabIndex = 0;
        //
        // courseLabel
        //
        courseLabel.Dock = DockStyle.Top;
        courseLabel.ForeColor = Color.FromArgb(90, 90, 100);
        courseLabel.Name = "courseLabel";
        courseLabel.Size = new Size(400, 24);
        courseLabel.TabIndex = 0;
        courseLabel.Text = "Course";
        courseLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // courseComboBox
        //
        courseComboBox.AccessibleName = "Course";
        courseComboBox.DisplayMember = "Name";
        courseComboBox.Dock = DockStyle.Top;
        courseComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        courseComboBox.FormattingEnabled = true;
        courseComboBox.Name = "courseComboBox";
        courseComboBox.TabIndex = 0;
        courseComboBox.SelectionChangeCommitted += CourseComboBox_SelectionChangeCommitted;
        //
        // timerRing
        //
        timerRing.AccessibleName = "Time left";
        timerRing.Caption = "Focus · 25 min";
        timerRing.CenterText = "25:00";
        timerRing.Dock = DockStyle.Fill;
        timerRing.MaxDiameter = 270;
        timerRing.Name = "timerRing";
        timerRing.TabIndex = 1;
        timerRing.Thickness = 12;
        //
        // messageLabel
        //
        messageLabel.Dock = DockStyle.Bottom;
        messageLabel.ForeColor = Color.FromArgb(15, 118, 110);
        messageLabel.Name = "messageLabel";
        messageLabel.Size = new Size(400, 30);
        messageLabel.TabIndex = 2;
        messageLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // buttonsLayout: three buttons, kept together in the middle.
        //
        buttonsLayout.ColumnCount = 5;
        buttonsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        buttonsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96F));
        buttonsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96F));
        buttonsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96F));
        buttonsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        buttonsLayout.Controls.Add(startButton, 1, 0);
        buttonsLayout.Controls.Add(pauseButton, 2, 0);
        buttonsLayout.Controls.Add(resetButton, 3, 0);
        buttonsLayout.Dock = DockStyle.Bottom;
        buttonsLayout.Margin = new Padding(0);
        buttonsLayout.Name = "buttonsLayout";
        buttonsLayout.RowCount = 1;
        buttonsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        buttonsLayout.Size = new Size(400, 42);
        buttonsLayout.TabIndex = 3;
        //
        // startButton
        //
        startButton.BackColor = Color.FromArgb(15, 118, 110);
        startButton.Cursor = Cursors.Hand;
        startButton.Dock = DockStyle.Fill;
        startButton.FlatAppearance.BorderSize = 0;
        startButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(17, 94, 89);
        startButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 138, 128);
        startButton.FlatStyle = FlatStyle.Flat;
        startButton.ForeColor = Color.White;
        startButton.Margin = new Padding(4, 2, 4, 2);
        startButton.Name = "startButton";
        startButton.TabIndex = 0;
        startButton.Text = "Start";
        startButton.UseVisualStyleBackColor = false;
        startButton.Click += StartButton_Click;
        //
        // pauseButton
        //
        pauseButton.BackColor = Color.FromArgb(245, 245, 247);
        pauseButton.Cursor = Cursors.Hand;
        pauseButton.Dock = DockStyle.Fill;
        pauseButton.FlatAppearance.BorderSize = 0;
        pauseButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 220, 227);
        pauseButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(231, 231, 235);
        pauseButton.FlatStyle = FlatStyle.Flat;
        pauseButton.ForeColor = Color.FromArgb(54, 54, 63);
        pauseButton.Margin = new Padding(4, 2, 4, 2);
        pauseButton.Name = "pauseButton";
        pauseButton.TabIndex = 1;
        pauseButton.Text = "Pause";
        pauseButton.UseVisualStyleBackColor = false;
        pauseButton.Click += PauseButton_Click;
        //
        // resetButton
        //
        resetButton.BackColor = Color.FromArgb(245, 245, 247);
        resetButton.Cursor = Cursors.Hand;
        resetButton.Dock = DockStyle.Fill;
        resetButton.FlatAppearance.BorderSize = 0;
        resetButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 220, 227);
        resetButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(231, 231, 235);
        resetButton.FlatStyle = FlatStyle.Flat;
        resetButton.ForeColor = Color.FromArgb(54, 54, 63);
        resetButton.Margin = new Padding(4, 2, 4, 2);
        resetButton.Name = "resetButton";
        resetButton.TabIndex = 2;
        resetButton.Text = "Reset";
        resetButton.UseVisualStyleBackColor = false;
        resetButton.Click += ResetButton_Click;
        //
        // lengthsLayout: focus and break minutes on one line.
        //
        lengthsLayout.ColumnCount = 6;
        lengthsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        lengthsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76F));
        lengthsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 62F));
        lengthsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 84F));
        lengthsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 62F));
        lengthsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        lengthsLayout.Controls.Add(workLabel, 1, 0);
        lengthsLayout.Controls.Add(workNumeric, 2, 0);
        lengthsLayout.Controls.Add(breakLabel, 3, 0);
        lengthsLayout.Controls.Add(breakNumeric, 4, 0);
        lengthsLayout.Dock = DockStyle.Bottom;
        lengthsLayout.Margin = new Padding(0);
        lengthsLayout.Name = "lengthsLayout";
        lengthsLayout.RowCount = 1;
        lengthsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        lengthsLayout.Size = new Size(400, 44);
        lengthsLayout.TabIndex = 4;
        //
        // workLabel
        //
        workLabel.Dock = DockStyle.Fill;
        workLabel.ForeColor = Color.FromArgb(90, 90, 100);
        workLabel.Margin = new Padding(0);
        workLabel.Name = "workLabel";
        workLabel.Text = "Focus min";
        workLabel.TextAlign = ContentAlignment.MiddleRight;
        //
        // workNumeric
        //
        workNumeric.AccessibleName = "Focus minutes";
        workNumeric.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        workNumeric.Margin = new Padding(8, 0, 0, 0);
        workNumeric.Maximum = 600M;
        workNumeric.Minimum = 1M;
        workNumeric.Name = "workNumeric";
        workNumeric.TabIndex = 0;
        workNumeric.Value = 25M;
        workNumeric.ValueChanged += Length_ValueChanged;
        //
        // breakLabel
        //
        breakLabel.Dock = DockStyle.Fill;
        breakLabel.ForeColor = Color.FromArgb(90, 90, 100);
        breakLabel.Margin = new Padding(0);
        breakLabel.Name = "breakLabel";
        breakLabel.Text = "Break min";
        breakLabel.TextAlign = ContentAlignment.MiddleRight;
        //
        // breakNumeric
        //
        breakNumeric.AccessibleName = "Break minutes";
        breakNumeric.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        breakNumeric.Margin = new Padding(8, 0, 0, 0);
        breakNumeric.Maximum = 600M;
        breakNumeric.Minimum = 1M;
        breakNumeric.Name = "breakNumeric";
        breakNumeric.TabIndex = 1;
        breakNumeric.Value = 5M;
        breakNumeric.ValueChanged += Length_ValueChanged;
        //
        // historyLayout: two small totals above the recent sessions.
        //
        historyLayout.ColumnCount = 2;
        historyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        historyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        historyLayout.Controls.Add(todayCard, 0, 0);
        historyLayout.Controls.Add(weekCard, 1, 0);
        historyLayout.Controls.Add(historyCard, 0, 1);
        historyLayout.SetColumnSpan(historyCard, 2);
        historyLayout.Dock = DockStyle.Fill;
        historyLayout.Margin = new Padding(0);
        historyLayout.Name = "historyLayout";
        historyLayout.RowCount = 2;
        historyLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 98F));
        historyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        historyLayout.TabIndex = 1;
        //
        // todayCard
        //
        todayCard.BackColor = Color.White;
        todayCard.Controls.Add(todayValueLabel);
        todayCard.Controls.Add(todayLabel);
        todayCard.Controls.Add(todayIcon);
        todayCard.Dock = DockStyle.Fill;
        todayCard.Margin = new Padding(0, 0, 6, 12);
        todayCard.Name = "todayCard";
        todayCard.Padding = new Padding(10, 10, 6, 10);
        todayCard.TabIndex = 0;
        //
        // todayIcon
        //
        todayIcon.Dock = DockStyle.Left;
        todayIcon.Glyph = "";
        todayIcon.Name = "todayIcon";
        todayIcon.Size = new Size(36, 66);
        todayIcon.TabIndex = 0;
        //
        // todayValueLabel
        //
        todayValueLabel.AutoEllipsis = true;
        todayValueLabel.Dock = DockStyle.Fill;
        todayValueLabel.Font = new Font("Bahnschrift SemiBold", 18F, FontStyle.Regular, GraphicsUnit.Point);
        todayValueLabel.ForeColor = Color.FromArgb(31, 41, 55);
        todayValueLabel.Name = "todayValueLabel";
        todayValueLabel.Padding = new Padding(8, 0, 0, 0);
        todayValueLabel.TabIndex = 1;
        todayValueLabel.Text = "—";
        todayValueLabel.TextAlign = ContentAlignment.BottomLeft;
        //
        // todayLabel
        //
        todayLabel.AutoEllipsis = true;
        todayLabel.Dock = DockStyle.Bottom;
        todayLabel.ForeColor = Color.FromArgb(90, 90, 100);
        todayLabel.Name = "todayLabel";
        todayLabel.Padding = new Padding(8, 0, 0, 0);
        todayLabel.Size = new Size(150, 24);
        todayLabel.TabIndex = 2;
        todayLabel.Text = "Course today";
        //
        // weekCard
        //
        weekCard.BackColor = Color.White;
        weekCard.Controls.Add(weekValueLabel);
        weekCard.Controls.Add(weekLabel);
        weekCard.Controls.Add(weekIcon);
        weekCard.Dock = DockStyle.Fill;
        weekCard.Margin = new Padding(6, 0, 0, 12);
        weekCard.Name = "weekCard";
        weekCard.Padding = new Padding(10, 10, 6, 10);
        weekCard.TabIndex = 1;
        //
        // weekIcon
        //
        weekIcon.Dock = DockStyle.Left;
        weekIcon.Glyph = "";
        weekIcon.Name = "weekIcon";
        weekIcon.Size = new Size(36, 66);
        weekIcon.TabIndex = 0;
        //
        // weekValueLabel
        //
        weekValueLabel.AutoEllipsis = true;
        weekValueLabel.Dock = DockStyle.Fill;
        weekValueLabel.Font = new Font("Bahnschrift SemiBold", 18F, FontStyle.Regular, GraphicsUnit.Point);
        weekValueLabel.ForeColor = Color.FromArgb(31, 41, 55);
        weekValueLabel.Name = "weekValueLabel";
        weekValueLabel.Padding = new Padding(8, 0, 0, 0);
        weekValueLabel.TabIndex = 1;
        weekValueLabel.Text = "—";
        weekValueLabel.TextAlign = ContentAlignment.BottomLeft;
        //
        // weekLabel
        //
        weekLabel.AutoEllipsis = true;
        weekLabel.Dock = DockStyle.Bottom;
        weekLabel.ForeColor = Color.FromArgb(90, 90, 100);
        weekLabel.Name = "weekLabel";
        weekLabel.Padding = new Padding(8, 0, 0, 0);
        weekLabel.Size = new Size(150, 24);
        weekLabel.TabIndex = 2;
        weekLabel.Text = "Course this week";
        //
        // historyCard
        //
        historyCard.BackColor = Color.White;
        historyCard.Controls.Add(sessionList);
        historyCard.Controls.Add(historyLabel);
        historyCard.Dock = DockStyle.Fill;
        historyCard.Margin = new Padding(0);
        historyCard.Name = "historyCard";
        historyCard.Padding = new Padding(16, 10, 16, 10);
        historyCard.TabIndex = 2;
        //
        // historyLabel
        //
        historyLabel.Dock = DockStyle.Top;
        historyLabel.Font = new Font("Bahnschrift SemiBold", 12F, FontStyle.Regular, GraphicsUnit.Point);
        historyLabel.ForeColor = Color.FromArgb(31, 41, 55);
        historyLabel.Name = "historyLabel";
        historyLabel.Size = new Size(300, 36);
        historyLabel.TabIndex = 0;
        historyLabel.Text = "Recent sessions";
        historyLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // sessionList
        //
        sessionList.AccessibleName = "Recent study sessions";
        sessionList.Dock = DockStyle.Fill;
        sessionList.EmptyText = "Finished focus rounds will appear here";
        sessionList.Name = "sessionList";
        sessionList.TabIndex = 1;
        //
        // countdownTimer
        //
        countdownTimer.Interval = 1000;
        countdownTimer.Tick += CountdownTimer_Tick;
        //
        // StudyTimerControl
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 245, 247);
        Controls.Add(mainLayout);
        Font = new Font("Segoe UI Variable Text", 10F);
        ForeColor = Color.FromArgb(31, 41, 55);
        Name = "StudyTimerControl";
        Padding = new Padding(32);
        Size = new Size(964, 711);
        Load += StudyTimerControl_Load;
        VisibleChanged += StudyTimerControl_VisibleChanged;
        ((System.ComponentModel.ISupportInitialize)workNumeric).EndInit();
        ((System.ComponentModel.ISupportInitialize)breakNumeric).EndInit();
        historyCard.ResumeLayout(false);
        weekCard.ResumeLayout(false);
        todayCard.ResumeLayout(false);
        historyLayout.ResumeLayout(false);
        lengthsLayout.ResumeLayout(false);
        buttonsLayout.ResumeLayout(false);
        timerCard.ResumeLayout(false);
        mainLayout.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel mainLayout;
    private Label titleLabel;
    private CardPanel timerCard;
    private Label courseLabel;
    private ComboBox courseComboBox;
    private ProgressRing timerRing;
    private Label messageLabel;
    private TableLayoutPanel buttonsLayout;
    private Button startButton;
    private Button pauseButton;
    private Button resetButton;
    private TableLayoutPanel lengthsLayout;
    private Label workLabel;
    private NumericUpDown workNumeric;
    private Label breakLabel;
    private NumericUpDown breakNumeric;
    private TableLayoutPanel historyLayout;
    private CardPanel todayCard;
    private IconBadge todayIcon;
    private Label todayValueLabel;
    private Label todayLabel;
    private CardPanel weekCard;
    private IconBadge weekIcon;
    private Label weekValueLabel;
    private Label weekLabel;
    private CardPanel historyCard;
    private Label historyLabel;
    private BadgeList sessionList;
    private System.Windows.Forms.Timer countdownTimer;
}
