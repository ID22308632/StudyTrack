namespace StudyTrack.Forms;

partial class CalendarControl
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

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        mainLayout = new TableLayoutPanel();
        titleLabel = new Label();
        calendarCard = new CardPanel();
        calendarGrid = new CalendarGrid();
        monthHeaderPanel = new Panel();
        monthLabel = new Label();
        navigationPanel = new FlowLayoutPanel();
        previousButton = new Button();
        nextButton = new Button();
        todayButton = new Button();
        dayCard = new CardPanel();
        listHost = new Panel();
        dailyListBox = new ListBox();
        emptyDayLabel = new Label();
        addPanel = new Panel();
        addButton = new Button();
        daySummaryLabel = new Label();
        dayTitleLabel = new Label();
        mainLayout.SuspendLayout();
        calendarCard.SuspendLayout();
        monthHeaderPanel.SuspendLayout();
        navigationPanel.SuspendLayout();
        dayCard.SuspendLayout();
        listHost.SuspendLayout();
        addPanel.SuspendLayout();
        SuspendLayout();
        //
        // mainLayout: the title, then the month card and the selected-day card side by side.
        //
        mainLayout.ColumnCount = 2;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 310F));
        mainLayout.Controls.Add(titleLabel, 0, 0);
        mainLayout.Controls.Add(calendarCard, 0, 1);
        mainLayout.Controls.Add(dayCard, 1, 1);
        mainLayout.SetColumnSpan(titleLabel, 2);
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
        titleLabel.Text = "Calendar";
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // calendarCard
        //
        calendarCard.BackColor = Color.White;
        calendarCard.Controls.Add(calendarGrid);
        calendarCard.Controls.Add(monthHeaderPanel);
        calendarCard.Dock = DockStyle.Fill;
        calendarCard.Margin = new Padding(0, 0, 16, 0);
        calendarCard.Name = "calendarCard";
        calendarCard.Padding = new Padding(16, 8, 16, 12);
        calendarCard.TabIndex = 0;
        //
        // monthHeaderPanel
        //
        monthHeaderPanel.Controls.Add(monthLabel);
        monthHeaderPanel.Controls.Add(navigationPanel);
        monthHeaderPanel.Dock = DockStyle.Top;
        monthHeaderPanel.Name = "monthHeaderPanel";
        monthHeaderPanel.Size = new Size(500, 52);
        monthHeaderPanel.TabIndex = 0;
        //
        // monthLabel
        //
        monthLabel.Dock = DockStyle.Fill;
        monthLabel.Font = new Font("Bahnschrift SemiBold", 16F, FontStyle.Regular, GraphicsUnit.Point);
        monthLabel.ForeColor = Color.FromArgb(31, 41, 55);
        monthLabel.Name = "monthLabel";
        monthLabel.Padding = new Padding(4, 0, 0, 0);
        monthLabel.Text = "Month";
        monthLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // navigationPanel: previous month, next month and Today.
        //
        navigationPanel.Controls.Add(previousButton);
        navigationPanel.Controls.Add(nextButton);
        navigationPanel.Controls.Add(todayButton);
        navigationPanel.Dock = DockStyle.Right;
        navigationPanel.Margin = new Padding(0);
        navigationPanel.Name = "navigationPanel";
        navigationPanel.Padding = new Padding(0, 10, 0, 0);
        navigationPanel.Size = new Size(176, 52);
        navigationPanel.TabIndex = 0;
        navigationPanel.WrapContents = false;
        //
        // previousButton
        //
        previousButton.AccessibleName = "Previous month";
        previousButton.BackColor = Color.FromArgb(245, 245, 247);
        previousButton.Cursor = Cursors.Hand;
        previousButton.FlatAppearance.BorderSize = 0;
        previousButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 220, 227);
        previousButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(231, 231, 235);
        previousButton.FlatStyle = FlatStyle.Flat;
        previousButton.Font = new Font("Segoe MDL2 Assets", 9F, FontStyle.Regular, GraphicsUnit.Point);
        previousButton.ForeColor = Color.FromArgb(54, 54, 63);
        previousButton.Margin = new Padding(0, 0, 6, 0);
        previousButton.Name = "previousButton";
        previousButton.Size = new Size(36, 32);
        previousButton.TabIndex = 0;
        previousButton.Text = "";
        previousButton.UseVisualStyleBackColor = false;
        previousButton.Click += PreviousButton_Click;
        //
        // nextButton
        //
        nextButton.AccessibleName = "Next month";
        nextButton.BackColor = Color.FromArgb(245, 245, 247);
        nextButton.Cursor = Cursors.Hand;
        nextButton.FlatAppearance.BorderSize = 0;
        nextButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 220, 227);
        nextButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(231, 231, 235);
        nextButton.FlatStyle = FlatStyle.Flat;
        nextButton.Font = new Font("Segoe MDL2 Assets", 9F, FontStyle.Regular, GraphicsUnit.Point);
        nextButton.ForeColor = Color.FromArgb(54, 54, 63);
        nextButton.Margin = new Padding(0, 0, 8, 0);
        nextButton.Name = "nextButton";
        nextButton.Size = new Size(36, 32);
        nextButton.TabIndex = 1;
        nextButton.Text = "";
        nextButton.UseVisualStyleBackColor = false;
        nextButton.Click += NextButton_Click;
        //
        // todayButton
        //
        todayButton.AccessibleName = "Today";
        todayButton.BackColor = Color.FromArgb(245, 245, 247);
        todayButton.Cursor = Cursors.Hand;
        todayButton.FlatAppearance.BorderSize = 0;
        todayButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 220, 227);
        todayButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(231, 231, 235);
        todayButton.FlatStyle = FlatStyle.Flat;
        todayButton.ForeColor = Color.FromArgb(54, 54, 63);
        todayButton.Margin = new Padding(0);
        todayButton.Name = "todayButton";
        todayButton.Size = new Size(80, 32);
        todayButton.TabIndex = 2;
        todayButton.Text = "Today";
        todayButton.UseVisualStyleBackColor = false;
        todayButton.Click += TodayButton_Click;
        //
        // calendarGrid
        //
        calendarGrid.Dock = DockStyle.Fill;
        calendarGrid.Margin = new Padding(0);
        calendarGrid.Name = "calendarGrid";
        calendarGrid.TabIndex = 1;
        calendarGrid.SelectedDateChanged += CalendarGrid_SelectedDateChanged;
        calendarGrid.DateDoubleClicked += CalendarGrid_DateDoubleClicked;
        //
        // dayCard: the selected day's date, its deadlines and the Add button.
        //
        dayCard.BackColor = Color.White;
        dayCard.Controls.Add(listHost);
        dayCard.Controls.Add(addPanel);
        dayCard.Controls.Add(daySummaryLabel);
        dayCard.Controls.Add(dayTitleLabel);
        dayCard.Dock = DockStyle.Fill;
        dayCard.Margin = new Padding(0);
        dayCard.Name = "dayCard";
        dayCard.Padding = new Padding(18, 14, 18, 16);
        dayCard.TabIndex = 1;
        //
        // dayTitleLabel
        //
        dayTitleLabel.AutoEllipsis = true;
        dayTitleLabel.Dock = DockStyle.Top;
        dayTitleLabel.Font = new Font("Bahnschrift SemiBold", 14F, FontStyle.Regular, GraphicsUnit.Point);
        dayTitleLabel.ForeColor = Color.FromArgb(31, 41, 55);
        dayTitleLabel.Name = "dayTitleLabel";
        dayTitleLabel.Size = new Size(270, 32);
        dayTitleLabel.Text = "Selected day";
        dayTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // daySummaryLabel
        //
        daySummaryLabel.Dock = DockStyle.Top;
        daySummaryLabel.ForeColor = Color.FromArgb(90, 90, 100);
        daySummaryLabel.Name = "daySummaryLabel";
        daySummaryLabel.Size = new Size(270, 30);
        daySummaryLabel.Text = "No deadlines";
        daySummaryLabel.TextAlign = ContentAlignment.TopLeft;
        //
        // listHost: the day's deadlines, or a short message when there are none.
        //
        listHost.Controls.Add(dailyListBox);
        listHost.Controls.Add(emptyDayLabel);
        listHost.Dock = DockStyle.Fill;
        listHost.Margin = new Padding(0);
        listHost.Name = "listHost";
        listHost.TabIndex = 0;
        //
        // dailyListBox
        //
        dailyListBox.BackColor = Color.White;
        dailyListBox.BorderStyle = BorderStyle.None;
        dailyListBox.Dock = DockStyle.Fill;
        dailyListBox.DrawMode = DrawMode.OwnerDrawVariable;
        dailyListBox.Font = new Font("Segoe UI Variable Text", 10F);
        dailyListBox.IntegralHeight = false;
        dailyListBox.Name = "dailyListBox";
        dailyListBox.TabIndex = 0;
        dailyListBox.DrawItem += DailyListBox_DrawItem;
        dailyListBox.MeasureItem += DailyListBox_MeasureItem;
        dailyListBox.MouseDoubleClick += DailyListBox_MouseDoubleClick;
        //
        // emptyDayLabel
        //
        emptyDayLabel.Dock = DockStyle.Fill;
        emptyDayLabel.Font = new Font("Segoe UI Variable Text", 10F);
        emptyDayLabel.ForeColor = Color.FromArgb(90, 90, 100);
        emptyDayLabel.Name = "emptyDayLabel";
        emptyDayLabel.Text = "Nothing due on this day";
        emptyDayLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // addPanel: keeps a gap between the list and the Add button.
        //
        addPanel.Controls.Add(addButton);
        addPanel.Dock = DockStyle.Bottom;
        addPanel.Name = "addPanel";
        addPanel.Padding = new Padding(0, 12, 0, 0);
        addPanel.Size = new Size(270, 52);
        addPanel.TabIndex = 1;
        //
        // addButton
        //
        addButton.BackColor = Color.FromArgb(15, 118, 110);
        addButton.Cursor = Cursors.Hand;
        addButton.Dock = DockStyle.Fill;
        addButton.FlatAppearance.BorderSize = 0;
        addButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(17, 94, 89);
        addButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 138, 128);
        addButton.FlatStyle = FlatStyle.Flat;
        addButton.ForeColor = Color.White;
        addButton.Name = "addButton";
        addButton.TabIndex = 0;
        addButton.Text = "Add assignment on this day";
        addButton.UseVisualStyleBackColor = false;
        addButton.Click += AddButton_Click;
        //
        // CalendarControl
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 245, 247);
        Controls.Add(mainLayout);
        Font = new Font("Segoe UI Variable Text", 10F);
        Name = "CalendarControl";
        Padding = new Padding(32);
        Size = new Size(900, 650);
        Load += CalendarControl_Load;
        VisibleChanged += CalendarControl_VisibleChanged;
        navigationPanel.ResumeLayout(false);
        navigationPanel.PerformLayout();
        monthHeaderPanel.ResumeLayout(false);
        calendarCard.ResumeLayout(false);
        listHost.ResumeLayout(false);
        addPanel.ResumeLayout(false);
        dayCard.ResumeLayout(false);
        mainLayout.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel mainLayout;
    private Label titleLabel;
    private CardPanel calendarCard;
    private Panel monthHeaderPanel;
    private Label monthLabel;
    private FlowLayoutPanel navigationPanel;
    private Button previousButton;
    private Button nextButton;
    private Button todayButton;
    private CalendarGrid calendarGrid;
    private CardPanel dayCard;
    private Label dayTitleLabel;
    private Label daySummaryLabel;
    private Panel listHost;
    private ListBox dailyListBox;
    private Label emptyDayLabel;
    private Panel addPanel;
    private Button addButton;
}
