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
        DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle rowStyle = new DataGridViewCellStyle();
        mainLayout = new TableLayoutPanel();
        titleLabel = new Label();
        timerLayout = new TableLayoutPanel();
        courseLabel = new Label();
        courseComboBox = new ComboBox();
        countdownLabel = new Label();
        modeLabel = new Label();
        buttonsLayout = new TableLayoutPanel();
        startButton = new Button();
        pauseButton = new Button();
        resetButton = new Button();
        messageLabel = new Label();
        workLabel = new Label();
        workNumeric = new NumericUpDown();
        breakLabel = new Label();
        breakNumeric = new NumericUpDown();
        historyLayout = new TableLayoutPanel();
        todayPanel = new Panel();
        todayAccent = new Panel();
        todayValueLabel = new Label();
        todayLabel = new Label();
        weekPanel = new Panel();
        weekAccent = new Panel();
        weekValueLabel = new Label();
        weekLabel = new Label();
        historyLabel = new Label();
        historyGrid = new DataGridView();
        dateColumn = new DataGridViewTextBoxColumn();
        courseColumn = new DataGridViewTextBoxColumn();
        minutesColumn = new DataGridViewTextBoxColumn();
        countdownTimer = new System.Windows.Forms.Timer(components);
        mainLayout.SuspendLayout();
        timerLayout.SuspendLayout();
        buttonsLayout.SuspendLayout();
        historyLayout.SuspendLayout();
        todayPanel.SuspendLayout();
        weekPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)workNumeric).BeginInit();
        ((System.ComponentModel.ISupportInitialize)breakNumeric).BeginInit();
        ((System.ComponentModel.ISupportInitialize)historyGrid).BeginInit();
        SuspendLayout();
        // mainLayout
        mainLayout.ColumnCount = 2;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
        mainLayout.RowCount = 2;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        mainLayout.Controls.Add(titleLabel, 0, 0);
        mainLayout.SetColumnSpan(titleLabel, 2);
        mainLayout.Controls.Add(timerLayout, 0, 1);
        mainLayout.Controls.Add(historyLayout, 1, 1);
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.Margin = new Padding(0);
        mainLayout.Name = "mainLayout";
        // titleLabel
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Font = new Font("Bahnschrift SemiBold", 24F, FontStyle.Regular, GraphicsUnit.Point);
        titleLabel.ForeColor = Color.FromArgb(15, 118, 110);
        titleLabel.Margin = new Padding(0);
        titleLabel.Name = "titleLabel";
        titleLabel.Text = "Study Timer";
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // timerLayout
        timerLayout.BackColor = Color.White;
        timerLayout.ColumnCount = 2;
        timerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        timerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92F));
        timerLayout.Controls.Add(courseLabel, 0, 0);
        timerLayout.SetColumnSpan(courseLabel, 2);
        timerLayout.Controls.Add(courseComboBox, 0, 1);
        timerLayout.SetColumnSpan(courseComboBox, 2);
        timerLayout.Controls.Add(countdownLabel, 0, 2);
        timerLayout.SetColumnSpan(countdownLabel, 2);
        timerLayout.Controls.Add(modeLabel, 0, 3);
        timerLayout.SetColumnSpan(modeLabel, 2);
        timerLayout.Controls.Add(buttonsLayout, 0, 4);
        timerLayout.SetColumnSpan(buttonsLayout, 2);
        timerLayout.Controls.Add(messageLabel, 0, 5);
        timerLayout.SetColumnSpan(messageLabel, 2);
        timerLayout.Controls.Add(workLabel, 0, 6);
        timerLayout.Controls.Add(workNumeric, 1, 6);
        timerLayout.Controls.Add(breakLabel, 0, 7);
        timerLayout.Controls.Add(breakNumeric, 1, 7);
        timerLayout.Dock = DockStyle.Fill;
        timerLayout.Margin = new Padding(0, 0, 16, 0);
        timerLayout.Name = "timerLayout";
        timerLayout.Padding = new Padding(18);
        timerLayout.RowCount = 8;
        timerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        timerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        timerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        timerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        timerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        timerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
        timerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        timerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        timerLayout.TabIndex = 0;
        // Course
        courseLabel.Dock = DockStyle.Fill;
        courseLabel.Font = new Font("Bahnschrift SemiBold", 11F, FontStyle.Regular, GraphicsUnit.Point);
        courseLabel.Margin = new Padding(0);
        courseLabel.Name = "courseLabel";
        courseLabel.Text = "Course";
        courseLabel.TextAlign = ContentAlignment.MiddleLeft;
        courseComboBox.AccessibleName = "Course";
        courseComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        courseComboBox.DisplayMember = "Name";
        courseComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        courseComboBox.FormattingEnabled = true;
        courseComboBox.Margin = new Padding(0);
        courseComboBox.Name = "courseComboBox";
        courseComboBox.TabIndex = 0;
        courseComboBox.SelectionChangeCommitted += CourseComboBox_SelectionChangeCommitted;
        // countdownLabel
        countdownLabel.Dock = DockStyle.Fill;
        countdownLabel.Font = new Font("Bahnschrift SemiBold", 52F, FontStyle.Regular, GraphicsUnit.Point);
        countdownLabel.ForeColor = Color.FromArgb(15, 118, 110);
        countdownLabel.Margin = new Padding(0);
        countdownLabel.Name = "countdownLabel";
        countdownLabel.Text = "25:00";
        countdownLabel.TextAlign = ContentAlignment.BottomCenter;
        // modeLabel
        modeLabel.Dock = DockStyle.Fill;
        modeLabel.Font = new Font("Bahnschrift SemiBold", 13F, FontStyle.Regular, GraphicsUnit.Point);
        modeLabel.Margin = new Padding(0);
        modeLabel.Name = "modeLabel";
        modeLabel.Text = "Work time";
        modeLabel.TextAlign = ContentAlignment.TopCenter;
        // buttonsLayout
        buttonsLayout.ColumnCount = 3;
        buttonsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        buttonsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        buttonsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
        buttonsLayout.Controls.Add(startButton, 0, 0);
        buttonsLayout.Controls.Add(pauseButton, 1, 0);
        buttonsLayout.Controls.Add(resetButton, 2, 0);
        buttonsLayout.Dock = DockStyle.Fill;
        buttonsLayout.Margin = new Padding(0, 6, 0, 6);
        buttonsLayout.Name = "buttonsLayout";
        buttonsLayout.RowCount = 1;
        buttonsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        buttonsLayout.TabIndex = 1;
        // startButton
        startButton.BackColor = Color.FromArgb(15, 118, 110);
        startButton.Cursor = Cursors.Hand;
        startButton.Dock = DockStyle.Fill;
        startButton.FlatAppearance.BorderSize = 0;
        startButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(17, 94, 89);
        startButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 138, 128);
        startButton.FlatStyle = FlatStyle.Flat;
        startButton.ForeColor = Color.White;
        startButton.Margin = new Padding(0, 0, 6, 0);
        startButton.Name = "startButton";
        startButton.TabIndex = 0;
        startButton.Text = "Start";
        startButton.UseVisualStyleBackColor = false;
        startButton.Click += StartButton_Click;
        // pauseButton
        pauseButton.BackColor = Color.FromArgb(245, 245, 247);
        pauseButton.Cursor = Cursors.Hand;
        pauseButton.Dock = DockStyle.Fill;
        pauseButton.FlatAppearance.BorderSize = 0;
        pauseButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 220, 227);
        pauseButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(231, 231, 235);
        pauseButton.FlatStyle = FlatStyle.Flat;
        pauseButton.ForeColor = Color.FromArgb(54, 54, 63);
        pauseButton.Margin = new Padding(3, 0, 3, 0);
        pauseButton.Name = "pauseButton";
        pauseButton.TabIndex = 1;
        pauseButton.Text = "Pause";
        pauseButton.UseVisualStyleBackColor = false;
        pauseButton.Click += PauseButton_Click;
        // resetButton
        resetButton.BackColor = Color.FromArgb(245, 245, 247);
        resetButton.Cursor = Cursors.Hand;
        resetButton.Dock = DockStyle.Fill;
        resetButton.FlatAppearance.BorderSize = 0;
        resetButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 220, 227);
        resetButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(231, 231, 235);
        resetButton.FlatStyle = FlatStyle.Flat;
        resetButton.ForeColor = Color.FromArgb(54, 54, 63);
        resetButton.Margin = new Padding(6, 0, 0, 0);
        resetButton.Name = "resetButton";
        resetButton.TabIndex = 2;
        resetButton.Text = "Reset";
        resetButton.UseVisualStyleBackColor = false;
        resetButton.Click += ResetButton_Click;
        // messageLabel
        messageLabel.Dock = DockStyle.Fill;
        messageLabel.ForeColor = Color.FromArgb(15, 118, 110);
        messageLabel.Margin = new Padding(0);
        messageLabel.Name = "messageLabel";
        messageLabel.TextAlign = ContentAlignment.MiddleCenter;
        // Work minutes
        workLabel.Dock = DockStyle.Fill;
        workLabel.Margin = new Padding(0);
        workLabel.Name = "workLabel";
        workLabel.Text = "Work minutes";
        workLabel.TextAlign = ContentAlignment.MiddleLeft;
        workNumeric.AccessibleName = "Work minutes";
        workNumeric.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        workNumeric.Margin = new Padding(0);
        workNumeric.Maximum = 600M;
        workNumeric.Minimum = 1M;
        workNumeric.Name = "workNumeric";
        workNumeric.TabIndex = 2;
        workNumeric.Value = 25M;
        workNumeric.ValueChanged += Length_ValueChanged;
        // Break minutes
        breakLabel.Dock = DockStyle.Fill;
        breakLabel.Margin = new Padding(0);
        breakLabel.Name = "breakLabel";
        breakLabel.Text = "Break minutes";
        breakLabel.TextAlign = ContentAlignment.MiddleLeft;
        breakNumeric.AccessibleName = "Break minutes";
        breakNumeric.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        breakNumeric.Margin = new Padding(0);
        breakNumeric.Maximum = 600M;
        breakNumeric.Minimum = 1M;
        breakNumeric.Name = "breakNumeric";
        breakNumeric.TabIndex = 3;
        breakNumeric.Value = 5M;
        breakNumeric.ValueChanged += Length_ValueChanged;
        // historyLayout
        historyLayout.ColumnCount = 2;
        historyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        historyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        historyLayout.Controls.Add(todayPanel, 0, 0);
        historyLayout.Controls.Add(weekPanel, 1, 0);
        historyLayout.Controls.Add(historyLabel, 0, 1);
        historyLayout.SetColumnSpan(historyLabel, 2);
        historyLayout.Controls.Add(historyGrid, 0, 2);
        historyLayout.SetColumnSpan(historyGrid, 2);
        historyLayout.Dock = DockStyle.Fill;
        historyLayout.Margin = new Padding(0);
        historyLayout.Name = "historyLayout";
        historyLayout.RowCount = 3;
        historyLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
        historyLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        historyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        historyLayout.TabIndex = 1;
        // todayPanel
        todayPanel.BackColor = Color.White;
        todayPanel.Controls.Add(todayValueLabel);
        todayPanel.Controls.Add(todayLabel);
        todayPanel.Controls.Add(todayAccent);
        todayPanel.Dock = DockStyle.Fill;
        todayPanel.Margin = new Padding(0, 0, 6, 0);
        todayPanel.Name = "todayPanel";
        todayAccent.BackColor = Color.FromArgb(15, 118, 110);
        todayAccent.Dock = DockStyle.Top;
        todayAccent.Height = 4;
        todayAccent.Name = "todayAccent";
        todayValueLabel.Dock = DockStyle.Fill;
        todayValueLabel.Font = new Font("Bahnschrift SemiBold", 19F, FontStyle.Regular, GraphicsUnit.Point);
        todayValueLabel.Name = "todayValueLabel";
        todayValueLabel.Padding = new Padding(12, 0, 0, 0);
        todayValueLabel.Text = "—";
        todayValueLabel.TextAlign = ContentAlignment.MiddleLeft;
        todayLabel.Dock = DockStyle.Bottom;
        todayLabel.ForeColor = Color.FromArgb(90, 90, 100);
        todayLabel.Height = 30;
        todayLabel.Name = "todayLabel";
        todayLabel.Padding = new Padding(12, 0, 0, 0);
        todayLabel.Text = "Today";
        // weekPanel
        weekPanel.BackColor = Color.White;
        weekPanel.Controls.Add(weekValueLabel);
        weekPanel.Controls.Add(weekLabel);
        weekPanel.Controls.Add(weekAccent);
        weekPanel.Dock = DockStyle.Fill;
        weekPanel.Margin = new Padding(6, 0, 0, 0);
        weekPanel.Name = "weekPanel";
        weekAccent.BackColor = Color.FromArgb(15, 118, 110);
        weekAccent.Dock = DockStyle.Top;
        weekAccent.Height = 4;
        weekAccent.Name = "weekAccent";
        weekValueLabel.Dock = DockStyle.Fill;
        weekValueLabel.Font = new Font("Bahnschrift SemiBold", 19F, FontStyle.Regular, GraphicsUnit.Point);
        weekValueLabel.Name = "weekValueLabel";
        weekValueLabel.Padding = new Padding(12, 0, 0, 0);
        weekValueLabel.Text = "—";
        weekValueLabel.TextAlign = ContentAlignment.MiddleLeft;
        weekLabel.Dock = DockStyle.Bottom;
        weekLabel.ForeColor = Color.FromArgb(90, 90, 100);
        weekLabel.Height = 30;
        weekLabel.Name = "weekLabel";
        weekLabel.Padding = new Padding(12, 0, 0, 0);
        weekLabel.Text = "This week";
        // historyLabel
        historyLabel.Dock = DockStyle.Fill;
        historyLabel.Font = new Font("Bahnschrift SemiBold", 12F, FontStyle.Regular, GraphicsUnit.Point);
        historyLabel.Margin = new Padding(0);
        historyLabel.Name = "historyLabel";
        historyLabel.Text = "Recent sessions";
        historyLabel.TextAlign = ContentAlignment.MiddleLeft;
        // historyGrid
        historyGrid.AccessibleName = "Recent study sessions";
        historyGrid.AllowUserToAddRows = false;
        historyGrid.AllowUserToDeleteRows = false;
        historyGrid.AllowUserToResizeRows = false;
        historyGrid.AutoGenerateColumns = false;
        historyGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        historyGrid.BackgroundColor = Color.White;
        historyGrid.BorderStyle = BorderStyle.None;
        historyGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        headerStyle.BackColor = Color.FromArgb(15, 118, 110);
        headerStyle.Font = new Font("Bahnschrift SemiBold", 10F, FontStyle.Regular, GraphicsUnit.Point);
        headerStyle.ForeColor = Color.White;
        headerStyle.SelectionBackColor = Color.FromArgb(15, 118, 110);
        headerStyle.SelectionForeColor = Color.White;
        historyGrid.ColumnHeadersDefaultCellStyle = headerStyle;
        historyGrid.ColumnHeadersHeight = 40;
        historyGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        historyGrid.Columns.AddRange(new DataGridViewColumn[] { dateColumn, courseColumn, minutesColumn });
        rowStyle.BackColor = Color.White;
        rowStyle.ForeColor = Color.FromArgb(31, 41, 55);
        rowStyle.SelectionBackColor = Color.FromArgb(15, 118, 110);
        rowStyle.SelectionForeColor = Color.White;
        historyGrid.DefaultCellStyle = rowStyle;
        historyGrid.Dock = DockStyle.Fill;
        historyGrid.EnableHeadersVisualStyles = false;
        historyGrid.GridColor = Color.FromArgb(229, 229, 235);
        historyGrid.Margin = new Padding(0);
        historyGrid.MultiSelect = false;
        historyGrid.Name = "historyGrid";
        historyGrid.ReadOnly = true;
        historyGrid.RowHeadersVisible = false;
        historyGrid.RowTemplate.Height = 38;
        historyGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        historyGrid.TabIndex = 0;
        // history columns
        dateColumn.DefaultCellStyle.Format = "g";
        dateColumn.FillWeight = 37F;
        dateColumn.HeaderText = "Date";
        dateColumn.MinimumWidth = 136;
        dateColumn.Name = "dateColumn";
        dateColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        courseColumn.FillWeight = 45F;
        courseColumn.HeaderText = "Course";
        courseColumn.MinimumWidth = 95;
        courseColumn.Name = "courseColumn";
        courseColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        minutesColumn.FillWeight = 18F;
        minutesColumn.HeaderText = "Minutes";
        minutesColumn.MinimumWidth = 72;
        minutesColumn.Name = "minutesColumn";
        minutesColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // countdownTimer
        countdownTimer.Interval = 1000;
        countdownTimer.Tick += CountdownTimer_Tick;
        // StudyTimerControl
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
        ((System.ComponentModel.ISupportInitialize)historyGrid).EndInit();
        weekPanel.ResumeLayout(true);
        todayPanel.ResumeLayout(true);
        historyLayout.ResumeLayout(true);
        buttonsLayout.ResumeLayout(true);
        timerLayout.ResumeLayout(true);
        mainLayout.ResumeLayout(true);
        ResumeLayout(true);
    }

    #endregion

    private TableLayoutPanel mainLayout;
    private Label titleLabel;
    private TableLayoutPanel timerLayout;
    private Label courseLabel;
    private ComboBox courseComboBox;
    private Label countdownLabel;
    private Label modeLabel;
    private TableLayoutPanel buttonsLayout;
    private Button startButton;
    private Button pauseButton;
    private Button resetButton;
    private Label messageLabel;
    private Label workLabel;
    private NumericUpDown workNumeric;
    private Label breakLabel;
    private NumericUpDown breakNumeric;
    private TableLayoutPanel historyLayout;
    private Panel todayPanel;
    private Panel todayAccent;
    private Label todayValueLabel;
    private Label todayLabel;
    private Panel weekPanel;
    private Panel weekAccent;
    private Label weekValueLabel;
    private Label weekLabel;
    private Label historyLabel;
    private DataGridView historyGrid;
    private DataGridViewTextBoxColumn dateColumn;
    private DataGridViewTextBoxColumn courseColumn;
    private DataGridViewTextBoxColumn minutesColumn;
    private System.Windows.Forms.Timer countdownTimer;
}
