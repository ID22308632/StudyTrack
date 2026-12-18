namespace StudyTrack.Forms;

partial class GradesControl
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
        DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle rowStyle = new DataGridViewCellStyle();
        mainLayout = new TableLayoutPanel();
        titleLabel = new Label();
        gpaCard = new CardPanel();
        gpaLabel = new Label();
        gpaIcon = new IconBadge();
        courseLayout = new TableLayoutPanel();
        courseLabel = new Label();
        courseComboBox = new ComboBox();
        gradesCard = new CardPanel();
        gridPanel = new Panel();
        gradesGrid = new DataGridView();
        nameColumn = new DataGridViewTextBoxColumn();
        scoreColumn = new DataGridViewTextBoxColumn();
        maxColumn = new DataGridViewTextBoxColumn();
        percentColumn = new DataGridViewTextBoxColumn();
        weightColumn = new DataGridViewTextBoxColumn();
        messageLabel = new Label();
        gradesHeaderPanel = new Panel();
        gradesTitleLabel = new Label();
        actionsPanel = new FlowLayoutPanel();
        addButton = new Button();
        editButton = new Button();
        deleteButton = new Button();
        summaryLayout = new TableLayoutPanel();
        averageCard = new CardPanel();
        averageRing = new ProgressRing();
        weightLabel = new Label();
        averageTitleLabel = new Label();
        calculatorCard = new CardPanel();
        calculatorLayout = new TableLayoutPanel();
        calculatorTitleLabel = new Label();
        finalWeightLabel = new Label();
        finalWeightNumeric = new NumericUpDown();
        targetLabel = new Label();
        targetNumeric = new NumericUpDown();
        calculateButton = new Button();
        resultLabel = new Label();
        mainLayout.SuspendLayout();
        gpaCard.SuspendLayout();
        courseLayout.SuspendLayout();
        gradesCard.SuspendLayout();
        gridPanel.SuspendLayout();
        gradesHeaderPanel.SuspendLayout();
        actionsPanel.SuspendLayout();
        summaryLayout.SuspendLayout();
        averageCard.SuspendLayout();
        calculatorCard.SuspendLayout();
        calculatorLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gradesGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)finalWeightNumeric).BeginInit();
        ((System.ComponentModel.ISupportInitialize)targetNumeric).BeginInit();
        SuspendLayout();
        //
        // mainLayout
        //
        mainLayout.ColumnCount = 2;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300F));
        mainLayout.Controls.Add(titleLabel, 0, 0);
        mainLayout.Controls.Add(gpaCard, 1, 0);
        mainLayout.Controls.Add(courseLayout, 0, 1);
        mainLayout.Controls.Add(gradesCard, 0, 2);
        mainLayout.Controls.Add(summaryLayout, 1, 1);
        mainLayout.SetRowSpan(summaryLayout, 2);
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.Margin = new Padding(0);
        mainLayout.Name = "mainLayout";
        mainLayout.RowCount = 3;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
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
        titleLabel.Text = "Grades";
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // gpaCard: the estimated GPA across all courses.
        //
        gpaCard.BackColor = Color.White;
        gpaCard.Controls.Add(gpaLabel);
        gpaCard.Controls.Add(gpaIcon);
        gpaCard.Dock = DockStyle.Fill;
        gpaCard.Margin = new Padding(0, 10, 0, 10);
        gpaCard.Name = "gpaCard";
        gpaCard.Padding = new Padding(10, 4, 12, 4);
        gpaCard.TabIndex = 0;
        //
        // gpaIcon
        //
        gpaIcon.Dock = DockStyle.Left;
        gpaIcon.Glyph = "";
        gpaIcon.Name = "gpaIcon";
        gpaIcon.ShowCircle = false;
        gpaIcon.Size = new Size(30, 36);
        gpaIcon.TabIndex = 0;
        //
        // gpaLabel
        //
        gpaLabel.AutoEllipsis = true;
        gpaLabel.Dock = DockStyle.Fill;
        gpaLabel.Font = new Font("Bahnschrift SemiBold", 11F, FontStyle.Regular, GraphicsUnit.Point);
        gpaLabel.ForeColor = Color.FromArgb(31, 41, 55);
        gpaLabel.Name = "gpaLabel";
        gpaLabel.Padding = new Padding(4, 0, 0, 0);
        gpaLabel.TabIndex = 1;
        gpaLabel.Text = "Estimated GPA —";
        gpaLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // courseLayout
        //
        courseLayout.ColumnCount = 2;
        courseLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 64F));
        courseLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        courseLayout.Controls.Add(courseLabel, 0, 0);
        courseLayout.Controls.Add(courseComboBox, 1, 0);
        courseLayout.Dock = DockStyle.Fill;
        courseLayout.Margin = new Padding(0, 0, 16, 12);
        courseLayout.Name = "courseLayout";
        courseLayout.RowCount = 1;
        courseLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        courseLayout.TabIndex = 1;
        //
        // courseLabel
        //
        courseLabel.Dock = DockStyle.Fill;
        courseLabel.ForeColor = Color.FromArgb(90, 90, 100);
        courseLabel.Margin = new Padding(0);
        courseLabel.Name = "courseLabel";
        courseLabel.Text = "Course";
        courseLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // courseComboBox
        //
        courseComboBox.AccessibleName = "Course";
        courseComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        courseComboBox.DisplayMember = "Name";
        courseComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        courseComboBox.FormattingEnabled = true;
        courseComboBox.Margin = new Padding(0);
        courseComboBox.Name = "courseComboBox";
        courseComboBox.TabIndex = 0;
        courseComboBox.SelectionChangeCommitted += CourseComboBox_SelectionChangeCommitted;
        //
        // gradesCard: the list of graded work with its buttons.
        //
        gradesCard.BackColor = Color.White;
        gradesCard.Controls.Add(gridPanel);
        gradesCard.Controls.Add(gradesHeaderPanel);
        gradesCard.Dock = DockStyle.Fill;
        gradesCard.Margin = new Padding(0, 0, 16, 0);
        gradesCard.Name = "gradesCard";
        gradesCard.Padding = new Padding(16, 10, 16, 14);
        gradesCard.TabIndex = 2;
        //
        // gradesHeaderPanel
        //
        gradesHeaderPanel.Controls.Add(gradesTitleLabel);
        gradesHeaderPanel.Controls.Add(actionsPanel);
        gradesHeaderPanel.Dock = DockStyle.Top;
        gradesHeaderPanel.Name = "gradesHeaderPanel";
        gradesHeaderPanel.Size = new Size(500, 48);
        gradesHeaderPanel.TabIndex = 0;
        //
        // gradesTitleLabel
        //
        gradesTitleLabel.Dock = DockStyle.Fill;
        gradesTitleLabel.Font = new Font("Bahnschrift SemiBold", 12F, FontStyle.Regular, GraphicsUnit.Point);
        gradesTitleLabel.ForeColor = Color.FromArgb(31, 41, 55);
        gradesTitleLabel.Name = "gradesTitleLabel";
        gradesTitleLabel.TabIndex = 0;
        gradesTitleLabel.Text = "Graded work";
        gradesTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // actionsPanel
        //
        actionsPanel.Controls.Add(addButton);
        actionsPanel.Controls.Add(editButton);
        actionsPanel.Controls.Add(deleteButton);
        actionsPanel.Dock = DockStyle.Right;
        actionsPanel.Margin = new Padding(0);
        actionsPanel.Name = "actionsPanel";
        actionsPanel.Padding = new Padding(0, 7, 0, 0);
        actionsPanel.Size = new Size(264, 48);
        actionsPanel.TabIndex = 1;
        actionsPanel.WrapContents = false;
        //
        // addButton
        //
        addButton.BackColor = Color.FromArgb(15, 118, 110);
        addButton.Cursor = Cursors.Hand;
        addButton.FlatAppearance.BorderSize = 0;
        addButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(17, 94, 89);
        addButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 138, 128);
        addButton.FlatStyle = FlatStyle.Flat;
        addButton.ForeColor = Color.White;
        addButton.Margin = new Padding(0, 0, 8, 0);
        addButton.Name = "addButton";
        addButton.Size = new Size(80, 32);
        addButton.TabIndex = 0;
        addButton.Text = "Add";
        addButton.UseVisualStyleBackColor = false;
        addButton.Click += AddButton_Click;
        //
        // editButton
        //
        editButton.BackColor = Color.FromArgb(245, 245, 247);
        editButton.Cursor = Cursors.Hand;
        editButton.FlatAppearance.BorderSize = 0;
        editButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 220, 227);
        editButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(231, 231, 235);
        editButton.FlatStyle = FlatStyle.Flat;
        editButton.ForeColor = Color.FromArgb(54, 54, 63);
        editButton.Margin = new Padding(0, 0, 8, 0);
        editButton.Name = "editButton";
        editButton.Size = new Size(80, 32);
        editButton.TabIndex = 1;
        editButton.Text = "Edit";
        editButton.UseVisualStyleBackColor = false;
        editButton.Click += EditButton_Click;
        //
        // deleteButton
        //
        deleteButton.BackColor = Color.FromArgb(245, 245, 247);
        deleteButton.Cursor = Cursors.Hand;
        deleteButton.FlatAppearance.BorderSize = 0;
        deleteButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 220, 227);
        deleteButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(231, 231, 235);
        deleteButton.FlatStyle = FlatStyle.Flat;
        deleteButton.ForeColor = Color.FromArgb(54, 54, 63);
        deleteButton.Margin = new Padding(0);
        deleteButton.Name = "deleteButton";
        deleteButton.Size = new Size(80, 32);
        deleteButton.TabIndex = 2;
        deleteButton.Text = "Delete";
        deleteButton.UseVisualStyleBackColor = false;
        deleteButton.Click += DeleteButton_Click;
        //
        // gridPanel
        //
        gridPanel.BackColor = Color.White;
        gridPanel.Controls.Add(gradesGrid);
        gridPanel.Controls.Add(messageLabel);
        gridPanel.Dock = DockStyle.Fill;
        gridPanel.Margin = new Padding(0);
        gridPanel.Name = "gridPanel";
        gridPanel.TabIndex = 1;
        //
        // gradesGrid: a quiet header so the list sits calmly inside its card.
        //
        gradesGrid.AccessibleName = "Grades";
        gradesGrid.AllowUserToAddRows = false;
        gradesGrid.AllowUserToDeleteRows = false;
        gradesGrid.AllowUserToResizeRows = false;
        gradesGrid.AutoGenerateColumns = false;
        gradesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gradesGrid.BackgroundColor = Color.White;
        gradesGrid.BorderStyle = BorderStyle.None;
        gradesGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        gradesGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        headerStyle.BackColor = Color.FromArgb(245, 245, 247);
        headerStyle.Font = new Font("Bahnschrift SemiBold", 10F, FontStyle.Regular, GraphicsUnit.Point);
        headerStyle.ForeColor = Color.FromArgb(55, 55, 65);
        headerStyle.SelectionBackColor = Color.FromArgb(245, 245, 247);
        headerStyle.SelectionForeColor = Color.FromArgb(55, 55, 65);
        gradesGrid.ColumnHeadersDefaultCellStyle = headerStyle;
        gradesGrid.ColumnHeadersHeight = 38;
        gradesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        gradesGrid.Columns.AddRange(new DataGridViewColumn[] {
            nameColumn, scoreColumn, maxColumn, percentColumn, weightColumn });
        rowStyle.BackColor = Color.White;
        rowStyle.ForeColor = Color.FromArgb(31, 41, 55);
        rowStyle.Padding = new Padding(6, 0, 0, 0);
        rowStyle.SelectionBackColor = Color.FromArgb(15, 118, 110);
        rowStyle.SelectionForeColor = Color.White;
        gradesGrid.DefaultCellStyle = rowStyle;
        gradesGrid.Dock = DockStyle.Fill;
        gradesGrid.EnableHeadersVisualStyles = false;
        gradesGrid.GridColor = Color.FromArgb(235, 235, 239);
        gradesGrid.Margin = new Padding(0);
        gradesGrid.MultiSelect = false;
        gradesGrid.Name = "gradesGrid";
        gradesGrid.ReadOnly = true;
        gradesGrid.RowHeadersVisible = false;
        gradesGrid.RowTemplate.Height = 42;
        gradesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gradesGrid.TabIndex = 0;
        //
        // Grade columns
        //
        nameColumn.FillWeight = 34F;
        nameColumn.HeaderText = "Name";
        nameColumn.MinimumWidth = 88;
        nameColumn.Name = "nameColumn";
        nameColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        scoreColumn.FillWeight = 15F;
        scoreColumn.HeaderText = "Score";
        scoreColumn.MinimumWidth = 52;
        scoreColumn.Name = "scoreColumn";
        scoreColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        scoreColumn.DefaultCellStyle.Format = "0.##";
        maxColumn.FillWeight = 13F;
        maxColumn.HeaderText = "Max";
        maxColumn.MinimumWidth = 48;
        maxColumn.Name = "maxColumn";
        maxColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        maxColumn.DefaultCellStyle.Format = "0.##";
        percentColumn.FillWeight = 18F;
        percentColumn.HeaderText = "Percent";
        percentColumn.MinimumWidth = 70;
        percentColumn.Name = "percentColumn";
        percentColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        percentColumn.DefaultCellStyle.Format = "0.##'%'";
        weightColumn.FillWeight = 20F;
        weightColumn.HeaderText = "Weight";
        weightColumn.MinimumWidth = 70;
        weightColumn.Name = "weightColumn";
        weightColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        weightColumn.DefaultCellStyle.Format = "0.##'%'";
        //
        // messageLabel
        //
        messageLabel.Dock = DockStyle.Fill;
        messageLabel.ForeColor = Color.FromArgb(90, 90, 100);
        messageLabel.Name = "messageLabel";
        messageLabel.Padding = new Padding(24);
        messageLabel.TextAlign = ContentAlignment.MiddleCenter;
        messageLabel.Visible = false;
        //
        // summaryLayout: the average and the final-exam calculator on the right.
        //
        summaryLayout.ColumnCount = 1;
        summaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        summaryLayout.Controls.Add(averageCard, 0, 0);
        summaryLayout.Controls.Add(calculatorCard, 0, 1);
        summaryLayout.Dock = DockStyle.Fill;
        summaryLayout.Margin = new Padding(0);
        summaryLayout.Name = "summaryLayout";
        summaryLayout.RowCount = 2;
        summaryLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 230F));
        summaryLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        summaryLayout.TabIndex = 3;
        //
        // averageCard
        //
        averageCard.BackColor = Color.White;
        averageCard.Controls.Add(averageRing);
        averageCard.Controls.Add(weightLabel);
        averageCard.Controls.Add(averageTitleLabel);
        averageCard.Dock = DockStyle.Fill;
        averageCard.Margin = new Padding(0, 0, 0, 12);
        averageCard.Name = "averageCard";
        averageCard.Padding = new Padding(16, 10, 16, 10);
        averageCard.TabIndex = 0;
        //
        // averageTitleLabel
        //
        averageTitleLabel.Dock = DockStyle.Top;
        averageTitleLabel.Font = new Font("Bahnschrift SemiBold", 12F, FontStyle.Regular, GraphicsUnit.Point);
        averageTitleLabel.ForeColor = Color.FromArgb(31, 41, 55);
        averageTitleLabel.Name = "averageTitleLabel";
        averageTitleLabel.Size = new Size(260, 32);
        averageTitleLabel.TabIndex = 0;
        averageTitleLabel.Text = "Weighted average";
        averageTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // averageRing
        //
        averageRing.AccessibleName = "Weighted average";
        averageRing.Caption = "No grades yet";
        averageRing.CenterText = "—";
        averageRing.Dock = DockStyle.Fill;
        averageRing.Name = "averageRing";
        averageRing.TabIndex = 1;
        averageRing.Thickness = 11;
        //
        // weightLabel
        //
        weightLabel.AutoEllipsis = true;
        weightLabel.Dock = DockStyle.Bottom;
        weightLabel.ForeColor = Color.FromArgb(90, 90, 100);
        weightLabel.Name = "weightLabel";
        weightLabel.Size = new Size(260, 26);
        weightLabel.TabIndex = 2;
        weightLabel.Text = "0% of the course graded";
        weightLabel.TextAlign = ContentAlignment.MiddleCenter;
        //
        // calculatorCard
        //
        calculatorCard.BackColor = Color.White;
        calculatorCard.Controls.Add(calculatorLayout);
        calculatorCard.Dock = DockStyle.Fill;
        calculatorCard.Margin = new Padding(0);
        calculatorCard.Name = "calculatorCard";
        calculatorCard.Padding = new Padding(16, 6, 16, 12);
        calculatorCard.TabIndex = 1;
        //
        // calculatorLayout
        //
        calculatorLayout.ColumnCount = 2;
        calculatorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        calculatorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92F));
        calculatorLayout.Controls.Add(calculatorTitleLabel, 0, 0);
        calculatorLayout.SetColumnSpan(calculatorTitleLabel, 2);
        calculatorLayout.Controls.Add(finalWeightLabel, 0, 1);
        calculatorLayout.Controls.Add(finalWeightNumeric, 1, 1);
        calculatorLayout.Controls.Add(targetLabel, 0, 2);
        calculatorLayout.Controls.Add(targetNumeric, 1, 2);
        calculatorLayout.Controls.Add(calculateButton, 0, 3);
        calculatorLayout.SetColumnSpan(calculateButton, 2);
        calculatorLayout.Controls.Add(resultLabel, 0, 4);
        calculatorLayout.SetColumnSpan(resultLabel, 2);
        calculatorLayout.Dock = DockStyle.Fill;
        calculatorLayout.Margin = new Padding(0);
        calculatorLayout.Name = "calculatorLayout";
        calculatorLayout.RowCount = 5;
        calculatorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        calculatorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        calculatorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        calculatorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        calculatorLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        calculatorLayout.TabIndex = 0;
        //
        // calculatorTitleLabel
        //
        calculatorTitleLabel.Dock = DockStyle.Fill;
        calculatorTitleLabel.Font = new Font("Bahnschrift SemiBold", 12F, FontStyle.Regular, GraphicsUnit.Point);
        calculatorTitleLabel.ForeColor = Color.FromArgb(31, 41, 55);
        calculatorTitleLabel.Margin = new Padding(0);
        calculatorTitleLabel.Name = "calculatorTitleLabel";
        calculatorTitleLabel.Text = "What do I need on the final?";
        calculatorTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // finalWeightLabel
        //
        finalWeightLabel.Dock = DockStyle.Fill;
        finalWeightLabel.ForeColor = Color.FromArgb(90, 90, 100);
        finalWeightLabel.Margin = new Padding(0);
        finalWeightLabel.Name = "finalWeightLabel";
        finalWeightLabel.Text = "Final exam weight %";
        finalWeightLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // finalWeightNumeric
        //
        finalWeightNumeric.AccessibleName = "Final exam weight %";
        finalWeightNumeric.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        finalWeightNumeric.DecimalPlaces = 2;
        finalWeightNumeric.Margin = new Padding(0);
        finalWeightNumeric.Maximum = 100M;
        finalWeightNumeric.Name = "finalWeightNumeric";
        finalWeightNumeric.TabIndex = 0;
        finalWeightNumeric.TextAlign = HorizontalAlignment.Right;
        finalWeightNumeric.Value = 40M;
        finalWeightNumeric.ValueChanged += CalculatorInput_ValueChanged;
        //
        // targetLabel
        //
        targetLabel.Dock = DockStyle.Fill;
        targetLabel.ForeColor = Color.FromArgb(90, 90, 100);
        targetLabel.Margin = new Padding(0);
        targetLabel.Name = "targetLabel";
        targetLabel.Text = "Target grade %";
        targetLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // targetNumeric
        //
        targetNumeric.AccessibleName = "Target grade %";
        targetNumeric.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        targetNumeric.DecimalPlaces = 2;
        targetNumeric.Margin = new Padding(0);
        targetNumeric.Maximum = 100M;
        targetNumeric.Name = "targetNumeric";
        targetNumeric.TabIndex = 1;
        targetNumeric.TextAlign = HorizontalAlignment.Right;
        targetNumeric.Value = 80M;
        targetNumeric.ValueChanged += CalculatorInput_ValueChanged;
        //
        // calculateButton
        //
        calculateButton.BackColor = Color.FromArgb(15, 118, 110);
        calculateButton.Cursor = Cursors.Hand;
        calculateButton.Dock = DockStyle.Fill;
        calculateButton.FlatAppearance.BorderSize = 0;
        calculateButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(17, 94, 89);
        calculateButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 138, 128);
        calculateButton.FlatStyle = FlatStyle.Flat;
        calculateButton.ForeColor = Color.White;
        calculateButton.Margin = new Padding(0, 8, 0, 4);
        calculateButton.Name = "calculateButton";
        calculateButton.TabIndex = 2;
        calculateButton.Text = "Calculate";
        calculateButton.UseVisualStyleBackColor = false;
        calculateButton.Click += CalculateButton_Click;
        //
        // resultLabel: gets a soft teal background once there is an answer.
        //
        resultLabel.Dock = DockStyle.Top;
        resultLabel.Font = new Font("Segoe UI Variable Text", 10F, FontStyle.Bold);
        resultLabel.ForeColor = Color.FromArgb(15, 118, 110);
        resultLabel.Margin = new Padding(0, 8, 0, 0);
        resultLabel.Name = "resultLabel";
        resultLabel.Padding = new Padding(10, 0, 10, 0);
        resultLabel.Size = new Size(260, 52);
        resultLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // GradesControl
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 245, 247);
        Controls.Add(mainLayout);
        Font = new Font("Segoe UI Variable Text", 10F);
        ForeColor = Color.FromArgb(31, 41, 55);
        Name = "GradesControl";
        Padding = new Padding(32);
        Size = new Size(964, 711);
        Load += GradesControl_Load;
        VisibleChanged += GradesControl_VisibleChanged;
        ((System.ComponentModel.ISupportInitialize)gradesGrid).EndInit();
        ((System.ComponentModel.ISupportInitialize)finalWeightNumeric).EndInit();
        ((System.ComponentModel.ISupportInitialize)targetNumeric).EndInit();
        calculatorLayout.ResumeLayout(false);
        calculatorCard.ResumeLayout(false);
        averageCard.ResumeLayout(false);
        summaryLayout.ResumeLayout(false);
        actionsPanel.ResumeLayout(false);
        gradesHeaderPanel.ResumeLayout(false);
        gridPanel.ResumeLayout(false);
        gradesCard.ResumeLayout(false);
        courseLayout.ResumeLayout(false);
        gpaCard.ResumeLayout(false);
        mainLayout.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel mainLayout;
    private Label titleLabel;
    private CardPanel gpaCard;
    private IconBadge gpaIcon;
    private Label gpaLabel;
    private TableLayoutPanel courseLayout;
    private Label courseLabel;
    private ComboBox courseComboBox;
    private CardPanel gradesCard;
    private Panel gradesHeaderPanel;
    private Label gradesTitleLabel;
    private FlowLayoutPanel actionsPanel;
    private Button addButton;
    private Button editButton;
    private Button deleteButton;
    private Panel gridPanel;
    private DataGridView gradesGrid;
    private DataGridViewTextBoxColumn nameColumn;
    private DataGridViewTextBoxColumn scoreColumn;
    private DataGridViewTextBoxColumn maxColumn;
    private DataGridViewTextBoxColumn percentColumn;
    private DataGridViewTextBoxColumn weightColumn;
    private Label messageLabel;
    private TableLayoutPanel summaryLayout;
    private CardPanel averageCard;
    private Label averageTitleLabel;
    private ProgressRing averageRing;
    private Label weightLabel;
    private CardPanel calculatorCard;
    private TableLayoutPanel calculatorLayout;
    private Label calculatorTitleLabel;
    private Label finalWeightLabel;
    private NumericUpDown finalWeightNumeric;
    private Label targetLabel;
    private NumericUpDown targetNumeric;
    private Button calculateButton;
    private Label resultLabel;
}
