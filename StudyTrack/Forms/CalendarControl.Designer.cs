namespace StudyTrack.Forms;

partial class CalendarControl
{
    private System.ComponentModel.IContainer components = null;
    private Label titleLabel;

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
        contentLayout = new TableLayoutPanel();
        monthLayout = new TableLayoutPanel();
        navigationLayout = new TableLayoutPanel();
        previousButton = new Button();
        monthLabel = new Label();
        nextButton = new Button();
        todayButton = new Button();
        calendarGrid = new CalendarGrid();
        dayGroup = new GroupBox();
        dayLayout = new TableLayoutPanel();
        listHost = new Panel();
        dailyListBox = new ListBox();
        emptyDayLabel = new Label();
        addButton = new Button();
        mainLayout.SuspendLayout();
        contentLayout.SuspendLayout();
        monthLayout.SuspendLayout();
        navigationLayout.SuspendLayout();
        dayGroup.SuspendLayout();
        dayLayout.SuspendLayout();
        listHost.SuspendLayout();
        SuspendLayout();
        // mainLayout
        mainLayout.ColumnCount = 1;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainLayout.RowCount = 2;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        mainLayout.Controls.Add(titleLabel, 0, 0);
        mainLayout.Controls.Add(contentLayout, 0, 1);
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.Margin = new Padding(0);
        mainLayout.Name = "mainLayout";
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Margin = new Padding(0);
        titleLabel.Font = new Font("Bahnschrift SemiBold", 24F, FontStyle.Regular, GraphicsUnit.Point);
        titleLabel.ForeColor = Color.FromArgb(15, 118, 110);
        titleLabel.Text = "Calendar";
        titleLabel.Name = "titleLabel";
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // contentLayout
        contentLayout.ColumnCount = 2;
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        contentLayout.RowCount = 1;
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        contentLayout.Dock = DockStyle.Fill;
        contentLayout.Margin = new Padding(0);
        contentLayout.Name = "contentLayout";
        contentLayout.Controls.Add(monthLayout, 0, 0);
        contentLayout.Controls.Add(dayGroup, 1, 0);
        // monthLayout
        monthLayout.ColumnCount = 1;
        monthLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        monthLayout.RowCount = 2;
        monthLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        monthLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        monthLayout.Dock = DockStyle.Fill;
        monthLayout.BackColor = Color.White;
        monthLayout.Margin = new Padding(0);
        monthLayout.Name = "monthLayout";
        monthLayout.Controls.Add(navigationLayout, 0, 0);
        monthLayout.Controls.Add(calendarGrid, 0, 1);
        // navigationLayout
        navigationLayout.ColumnCount = 4;
        navigationLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42F));
        navigationLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        navigationLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42F));
        navigationLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 66F));
        navigationLayout.RowCount = 1;
        navigationLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        navigationLayout.Dock = DockStyle.Fill;
        navigationLayout.Margin = new Padding(0);
        navigationLayout.Name = "navigationLayout";
        navigationLayout.Controls.Add(previousButton, 0, 0);
        navigationLayout.Controls.Add(monthLabel, 1, 0);
        navigationLayout.Controls.Add(nextButton, 2, 0);
        navigationLayout.Controls.Add(todayButton, 3, 0);
        monthLabel.Dock = DockStyle.Fill;
        monthLabel.Font = new Font("Bahnschrift SemiBold", 12F, FontStyle.Regular, GraphicsUnit.Point);
        monthLabel.TextAlign = ContentAlignment.MiddleCenter;
        monthLabel.Name = "monthLabel";
        previousButton.Name = "previousButton";
        previousButton.Text = "<";
        previousButton.AccessibleName = "Previous month";
        previousButton.Dock = DockStyle.Fill;
        previousButton.Margin = new Padding(4, 6, 4, 6);
        previousButton.BackColor = Color.FromArgb(15, 118, 110);
        previousButton.ForeColor = Color.White;
        previousButton.FlatStyle = FlatStyle.Flat;
        previousButton.FlatAppearance.BorderSize = 0;
        previousButton.UseVisualStyleBackColor = false;
        previousButton.Click += PreviousButton_Click;
        nextButton.Name = "nextButton";
        nextButton.Text = ">";
        nextButton.AccessibleName = "Next month";
        nextButton.Dock = DockStyle.Fill;
        nextButton.Margin = new Padding(4, 6, 4, 6);
        nextButton.BackColor = Color.FromArgb(15, 118, 110);
        nextButton.ForeColor = Color.White;
        nextButton.FlatStyle = FlatStyle.Flat;
        nextButton.FlatAppearance.BorderSize = 0;
        nextButton.UseVisualStyleBackColor = false;
        nextButton.Click += NextButton_Click;
        todayButton.Name = "todayButton";
        todayButton.Text = "Today";
        todayButton.AccessibleName = "Today";
        todayButton.Dock = DockStyle.Fill;
        todayButton.Margin = new Padding(4, 6, 4, 6);
        todayButton.BackColor = Color.FromArgb(15, 118, 110);
        todayButton.ForeColor = Color.White;
        todayButton.FlatStyle = FlatStyle.Flat;
        todayButton.FlatAppearance.BorderSize = 0;
        todayButton.UseVisualStyleBackColor = false;
        todayButton.Click += TodayButton_Click;
        calendarGrid.Dock = DockStyle.Fill;
        calendarGrid.Margin = new Padding(0);
        calendarGrid.Name = "calendarGrid";
        calendarGrid.SelectedDateChanged += CalendarGrid_SelectedDateChanged;
        calendarGrid.DateDoubleClicked += CalendarGrid_DateDoubleClicked;
        // dayGroup
        dayGroup.Dock = DockStyle.Fill;
        dayGroup.BackColor = Color.White;
        dayGroup.Font = new Font("Bahnschrift SemiBold", 11F, FontStyle.Regular, GraphicsUnit.Point);
        dayGroup.Margin = new Padding(12, 0, 0, 0);
        dayGroup.Padding = new Padding(8);
        dayGroup.Name = "dayGroup";
        dayGroup.Text = "Selected day";
        dayGroup.Controls.Add(dayLayout);
        dayLayout.ColumnCount = 1;
        dayLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        dayLayout.RowCount = 2;
        dayLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        dayLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        dayLayout.Dock = DockStyle.Fill;
        dayLayout.Margin = new Padding(0);
        dayLayout.Controls.Add(listHost, 0, 0);
        dayLayout.Controls.Add(addButton, 0, 1);
        listHost.Dock = DockStyle.Fill;
        listHost.Margin = new Padding(0);
        listHost.Controls.Add(dailyListBox);
        listHost.Controls.Add(emptyDayLabel);
        dailyListBox.Dock = DockStyle.Fill;
        dailyListBox.Name = "dailyListBox";
        dailyListBox.BackColor = Color.White;
        dailyListBox.BorderStyle = BorderStyle.None;
        dailyListBox.Font = new Font("Segoe UI Variable Text", 10F);
        dailyListBox.IntegralHeight = false;
        dailyListBox.DrawMode = DrawMode.OwnerDrawVariable;
        dailyListBox.DrawItem += DailyListBox_DrawItem;
        dailyListBox.MeasureItem += DailyListBox_MeasureItem;
        dailyListBox.MouseDoubleClick += DailyListBox_MouseDoubleClick;
        emptyDayLabel.Dock = DockStyle.Fill;
        emptyDayLabel.Name = "emptyDayLabel";
        emptyDayLabel.Font = new Font("Segoe UI Variable Text", 10F);
        emptyDayLabel.ForeColor = Color.DimGray;
        emptyDayLabel.Text = "No deadlines on this day";
        emptyDayLabel.TextAlign = ContentAlignment.MiddleCenter;
        addButton.Dock = DockStyle.Fill;
        addButton.Margin = new Padding(0, 8, 0, 0);
        addButton.Name = "addButton";
        addButton.Text = "Add assignment on this date";
        addButton.Font = new Font("Segoe UI Variable Text", 10F);
        addButton.BackColor = Color.FromArgb(15, 118, 110);
        addButton.ForeColor = Color.White;
        addButton.FlatStyle = FlatStyle.Flat;
        addButton.FlatAppearance.BorderSize = 0;
        addButton.UseVisualStyleBackColor = false;
        addButton.Click += AddButton_Click;
        // CalendarControl
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 245, 247);
        Controls.Add(mainLayout);
        Font = new Font("Segoe UI Variable Text", 10F);
        Padding = new Padding(32);
        Name = "CalendarControl";
        Size = new Size(900, 650);
        Load += CalendarControl_Load;
        VisibleChanged += CalendarControl_VisibleChanged;
        listHost.ResumeLayout(false);
        dayLayout.ResumeLayout(false);
        dayGroup.ResumeLayout(false);
        navigationLayout.ResumeLayout(false);
        monthLayout.ResumeLayout(false);
        contentLayout.ResumeLayout(false);
        mainLayout.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel mainLayout;
    private TableLayoutPanel contentLayout;
    private TableLayoutPanel monthLayout;
    private TableLayoutPanel navigationLayout;
    private Button previousButton;
    private Button nextButton;
    private Button todayButton;
    private Label monthLabel;
    private CalendarGrid calendarGrid;
    private GroupBox dayGroup;
    private TableLayoutPanel dayLayout;
    private Panel listHost;
    private ListBox dailyListBox;
    private Label emptyDayLabel;
    private Button addButton;
}
