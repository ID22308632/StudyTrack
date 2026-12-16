namespace StudyTrack.Forms;

partial class DashboardControl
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
        summaryLayout = new TableLayoutPanel();
        totalCard = new Panel();
        totalValueLabel = new Label();
        totalCaptionLabel = new Label();
        totalAccentPanel = new Panel();
        dueCard = new Panel();
        dueValueLabel = new Label();
        dueCaptionLabel = new Label();
        dueAccentPanel = new Panel();
        overdueCard = new Panel();
        overdueValueLabel = new Label();
        overdueCaptionLabel = new Label();
        overdueAccentPanel = new Panel();
        completedCard = new Panel();
        completedValueLabel = new Label();
        completedCaptionLabel = new Label();
        completedAccentPanel = new Panel();
        deadlinesGroup = new GroupBox();
        deadlinesGrid = new DataGridView();
        titleColumn = new DataGridViewTextBoxColumn();
        courseColumn = new DataGridViewTextBoxColumn();
        dueDateColumn = new DataGridViewTextBoxColumn();
        urgencyColumn = new DataGridViewTextBoxColumn();
        emptyDeadlinesLabel = new Label();
        chartsLayout = new TableLayoutPanel();
        tasksPerCourseChart = new TasksPerCourseChart();
        completionDonutChart = new CompletionDonutChart();
        DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle rowStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle courseStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle dateStyle = new DataGridViewCellStyle();
        mainLayout.SuspendLayout();
        summaryLayout.SuspendLayout();
        deadlinesGroup.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)deadlinesGrid).BeginInit();
        SuspendLayout();
        // mainLayout
        mainLayout.ColumnCount = 1;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainLayout.RowCount = 4;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 112F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 264F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        mainLayout.Dock = DockStyle.Top;
        // 440 for the fixed rows, 12 for the gap and 208 for both charts.
        mainLayout.MinimumSize = new Size(0, 660);
        mainLayout.Margin = new Padding(0);
        mainLayout.Name = "mainLayout";
        mainLayout.Controls.Add(titleLabel, 0, 0);
        mainLayout.Controls.Add(summaryLayout, 0, 1);
        mainLayout.Controls.Add(deadlinesGroup, 0, 2);
        mainLayout.Controls.Add(chartsLayout, 0, 3);
        // chartsLayout
        chartsLayout.ColumnCount = 2;
        chartsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        chartsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        chartsLayout.RowCount = 1;
        chartsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        chartsLayout.Dock = DockStyle.Fill;
        chartsLayout.Margin = new Padding(0, 12, 0, 0);
        chartsLayout.Name = "chartsLayout";
        chartsLayout.Controls.Add(tasksPerCourseChart, 0, 0);
        chartsLayout.Controls.Add(completionDonutChart, 1, 0);
        tasksPerCourseChart.Dock = DockStyle.Fill;
        tasksPerCourseChart.Margin = new Padding(0, 0, 12, 0);
        tasksPerCourseChart.Name = "tasksPerCourseChart";
        completionDonutChart.Dock = DockStyle.Fill;
        completionDonutChart.Margin = new Padding(0);
        completionDonutChart.Name = "completionDonutChart";
        // titleLabel
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Margin = new Padding(0);
        titleLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(139, 30, 63);
        titleLabel.Name = "titleLabel";
        titleLabel.Text = "Dashboard";
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // summaryLayout
        summaryLayout.Dock = DockStyle.Fill;
        summaryLayout.Margin = new Padding(0);
        summaryLayout.Name = "summaryLayout";
        summaryLayout.ColumnCount = 4;
        summaryLayout.RowCount = 1;
        summaryLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        summaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        summaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        summaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        summaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        // totalCard
        summaryLayout.Controls.Add(totalCard, 0, 0);
        totalCard.Dock = DockStyle.Fill;
        totalCard.Margin = new Padding(0, 0, 12, 12);
        totalCard.BackColor = Color.White;
        totalCard.Name = "totalCard";
        totalCard.Controls.Add(totalValueLabel);
        totalCard.Controls.Add(totalCaptionLabel);
        totalCard.Controls.Add(totalAccentPanel);
        totalAccentPanel.Dock = DockStyle.Top;
        totalAccentPanel.Height = 4;
        totalAccentPanel.BackColor = Color.FromArgb(139, 30, 63);
        totalAccentPanel.Name = "totalAccentPanel";
        totalValueLabel.Dock = DockStyle.Fill;
        totalValueLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        totalValueLabel.ForeColor = Color.FromArgb(31, 41, 55);
        totalValueLabel.Padding = new Padding(12, 0, 4, 0);
        totalValueLabel.TextAlign = ContentAlignment.MiddleLeft;
        totalValueLabel.Text = "—";
        totalValueLabel.Name = "totalValueLabel";
        totalCaptionLabel.Dock = DockStyle.Bottom;
        totalCaptionLabel.Height = 28;
        totalCaptionLabel.Font = new Font("Segoe UI", 9F);
        totalCaptionLabel.ForeColor = Color.FromArgb(90, 90, 100);
        totalCaptionLabel.Padding = new Padding(12, 0, 4, 6);
        totalCaptionLabel.Text = "Total tasks";
        totalCaptionLabel.Name = "totalCaptionLabel";
        // dueCard
        summaryLayout.Controls.Add(dueCard, 1, 0);
        dueCard.Dock = DockStyle.Fill;
        dueCard.Margin = new Padding(0, 0, 12, 12);
        dueCard.BackColor = Color.White;
        dueCard.Name = "dueCard";
        dueCard.Controls.Add(dueValueLabel);
        dueCard.Controls.Add(dueCaptionLabel);
        dueCard.Controls.Add(dueAccentPanel);
        dueAccentPanel.Dock = DockStyle.Top;
        dueAccentPanel.Height = 4;
        dueAccentPanel.BackColor = Color.FromArgb(139, 30, 63);
        dueAccentPanel.Name = "dueAccentPanel";
        dueValueLabel.Dock = DockStyle.Fill;
        dueValueLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        dueValueLabel.ForeColor = Color.FromArgb(31, 41, 55);
        dueValueLabel.Padding = new Padding(12, 0, 4, 0);
        dueValueLabel.TextAlign = ContentAlignment.MiddleLeft;
        dueValueLabel.Text = "—";
        dueValueLabel.Name = "dueValueLabel";
        dueCaptionLabel.Dock = DockStyle.Bottom;
        dueCaptionLabel.Height = 28;
        dueCaptionLabel.Font = new Font("Segoe UI", 9F);
        dueCaptionLabel.ForeColor = Color.FromArgb(90, 90, 100);
        dueCaptionLabel.Padding = new Padding(12, 0, 4, 6);
        dueCaptionLabel.Text = "Due this week";
        dueCaptionLabel.Name = "dueCaptionLabel";
        // overdueCard
        summaryLayout.Controls.Add(overdueCard, 2, 0);
        overdueCard.Dock = DockStyle.Fill;
        overdueCard.Margin = new Padding(0, 0, 12, 12);
        overdueCard.BackColor = Color.White;
        overdueCard.Name = "overdueCard";
        overdueCard.Controls.Add(overdueValueLabel);
        overdueCard.Controls.Add(overdueCaptionLabel);
        overdueCard.Controls.Add(overdueAccentPanel);
        overdueAccentPanel.Dock = DockStyle.Top;
        overdueAccentPanel.Height = 4;
        overdueAccentPanel.BackColor = Color.FromArgb(139, 30, 63);
        overdueAccentPanel.Name = "overdueAccentPanel";
        overdueValueLabel.Dock = DockStyle.Fill;
        overdueValueLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        overdueValueLabel.ForeColor = Color.FromArgb(31, 41, 55);
        overdueValueLabel.Padding = new Padding(12, 0, 4, 0);
        overdueValueLabel.TextAlign = ContentAlignment.MiddleLeft;
        overdueValueLabel.Text = "—";
        overdueValueLabel.Name = "overdueValueLabel";
        overdueCaptionLabel.Dock = DockStyle.Bottom;
        overdueCaptionLabel.Height = 28;
        overdueCaptionLabel.Font = new Font("Segoe UI", 9F);
        overdueCaptionLabel.ForeColor = Color.FromArgb(90, 90, 100);
        overdueCaptionLabel.Padding = new Padding(12, 0, 4, 6);
        overdueCaptionLabel.Text = "Overdue";
        overdueCaptionLabel.Name = "overdueCaptionLabel";
        // completedCard
        summaryLayout.Controls.Add(completedCard, 3, 0);
        completedCard.Dock = DockStyle.Fill;
        completedCard.Margin = new Padding(0, 0, 12, 12);
        completedCard.BackColor = Color.White;
        completedCard.Name = "completedCard";
        completedCard.Controls.Add(completedValueLabel);
        completedCard.Controls.Add(completedCaptionLabel);
        completedCard.Controls.Add(completedAccentPanel);
        completedAccentPanel.Dock = DockStyle.Top;
        completedAccentPanel.Height = 4;
        completedAccentPanel.BackColor = Color.FromArgb(139, 30, 63);
        completedAccentPanel.Name = "completedAccentPanel";
        completedValueLabel.Dock = DockStyle.Fill;
        completedValueLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        completedValueLabel.ForeColor = Color.FromArgb(31, 41, 55);
        completedValueLabel.Padding = new Padding(12, 0, 4, 0);
        completedValueLabel.TextAlign = ContentAlignment.MiddleLeft;
        completedValueLabel.Text = "—";
        completedValueLabel.Name = "completedValueLabel";
        completedCaptionLabel.Dock = DockStyle.Bottom;
        completedCaptionLabel.Height = 28;
        completedCaptionLabel.Font = new Font("Segoe UI", 9F);
        completedCaptionLabel.ForeColor = Color.FromArgb(90, 90, 100);
        completedCaptionLabel.Padding = new Padding(12, 0, 4, 6);
        completedCaptionLabel.Text = "Completed %";
        completedCaptionLabel.Name = "completedCaptionLabel";
        // deadlinesGroup
        deadlinesGroup.Dock = DockStyle.Fill;
        deadlinesGroup.Margin = new Padding(0, 4, 0, 0);
        deadlinesGroup.Padding = new Padding(12);
        deadlinesGroup.BackColor = Color.White;
        deadlinesGroup.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        deadlinesGroup.Name = "deadlinesGroup";
        deadlinesGroup.Text = "Next 5 deadlines";
        deadlinesGroup.Controls.Add(deadlinesGrid);
        deadlinesGroup.Controls.Add(emptyDeadlinesLabel);
        // deadlinesGrid
        headerStyle.BackColor = Color.FromArgb(245, 245, 247);
        headerStyle.ForeColor = Color.FromArgb(55, 55, 65);
        headerStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        rowStyle.Font = new Font("Segoe UI", 9F);
        rowStyle.BackColor = Color.White;
        rowStyle.ForeColor = Color.FromArgb(31, 41, 55);
        rowStyle.SelectionBackColor = Color.FromArgb(139, 30, 63);
        rowStyle.SelectionForeColor = Color.White;
        deadlinesGrid.ColumnHeadersDefaultCellStyle = headerStyle;
        deadlinesGrid.DefaultCellStyle = rowStyle;
        deadlinesGrid.ColumnHeadersHeight = 32;
        deadlinesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        deadlinesGrid.RowTemplate.Height = 36;
        deadlinesGrid.AutoGenerateColumns = false;
        deadlinesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        deadlinesGrid.Columns.AddRange(new DataGridViewColumn[] { titleColumn, courseColumn, dueDateColumn, urgencyColumn });
        deadlinesGrid.AllowUserToAddRows = false;
        deadlinesGrid.AllowUserToDeleteRows = false;
        deadlinesGrid.AllowUserToResizeRows = false;
        deadlinesGrid.ReadOnly = true;
        deadlinesGrid.RowHeadersVisible = false;
        deadlinesGrid.MultiSelect = false;
        deadlinesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        deadlinesGrid.Dock = DockStyle.Fill;
        deadlinesGrid.BackgroundColor = Color.White;
        deadlinesGrid.BorderStyle = BorderStyle.None;
        deadlinesGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        deadlinesGrid.GridColor = Color.FromArgb(235, 235, 239);
        deadlinesGrid.EnableHeadersVisualStyles = false;
        deadlinesGrid.Name = "deadlinesGrid";
        deadlinesGrid.CellPainting += DeadlinesGrid_CellPainting;
        deadlinesGrid.DataError += DeadlinesGrid_DataError;
        titleColumn.Name = "titleColumn";
        titleColumn.HeaderText = "Title";
        titleColumn.FillWeight = 38F;
        titleColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        courseColumn.Name = "courseColumn";
        courseColumn.HeaderText = "Course";
        courseColumn.FillWeight = 27F;
        courseColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        courseStyle.Padding = new Padding(20, 0, 0, 0);
        courseColumn.DefaultCellStyle = courseStyle;
        dueDateColumn.Name = "dueDateColumn";
        dueDateColumn.HeaderText = "Due date";
        dueDateColumn.FillWeight = 20F;
        dueDateColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        dateStyle.Format = "dd MMM yyyy";
        dueDateColumn.DefaultCellStyle = dateStyle;
        urgencyColumn.Name = "urgencyColumn";
        urgencyColumn.HeaderText = "Urgency";
        urgencyColumn.FillWeight = 15F;
        urgencyColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // emptyDeadlinesLabel
        emptyDeadlinesLabel.Dock = DockStyle.Fill;
        emptyDeadlinesLabel.Font = new Font("Segoe UI", 9F);
        emptyDeadlinesLabel.ForeColor = Color.FromArgb(90, 90, 100);
        emptyDeadlinesLabel.TextAlign = ContentAlignment.MiddleCenter;
        emptyDeadlinesLabel.Name = "emptyDeadlinesLabel";
        emptyDeadlinesLabel.Text = "No upcoming deadlines";
        // DashboardControl
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        AutoScroll = true;
        BackColor = Color.FromArgb(245, 245, 247);
        Controls.Add(mainLayout);
        Font = new Font("Segoe UI", 9F);
        Name = "DashboardControl";
        Padding = new Padding(32);
        Size = new Size(900, 650);
        Load += DashboardControl_Load;
        VisibleChanged += DashboardControl_VisibleChanged;
        Resize += DashboardControl_Resize;
        mainLayout.ResumeLayout(false);
        summaryLayout.ResumeLayout(false);
        deadlinesGroup.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)deadlinesGrid).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel mainLayout;
    private TableLayoutPanel summaryLayout;
    private Panel totalCard;
    private Panel totalAccentPanel;
    private Label totalValueLabel;
    private Label totalCaptionLabel;
    private Panel dueCard;
    private Panel dueAccentPanel;
    private Label dueValueLabel;
    private Label dueCaptionLabel;
    private Panel overdueCard;
    private Panel overdueAccentPanel;
    private Label overdueValueLabel;
    private Label overdueCaptionLabel;
    private Panel completedCard;
    private Panel completedAccentPanel;
    private Label completedValueLabel;
    private Label completedCaptionLabel;
    private GroupBox deadlinesGroup;
    private DataGridView deadlinesGrid;
    private DataGridViewTextBoxColumn titleColumn;
    private DataGridViewTextBoxColumn courseColumn;
    private DataGridViewTextBoxColumn dueDateColumn;
    private DataGridViewTextBoxColumn urgencyColumn;
    private Label emptyDeadlinesLabel;
    private TableLayoutPanel chartsLayout;
    private TasksPerCourseChart tasksPerCourseChart;
    private CompletionDonutChart completionDonutChart;
}
