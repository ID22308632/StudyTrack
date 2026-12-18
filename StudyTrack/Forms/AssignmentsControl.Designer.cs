namespace StudyTrack.Forms;

partial class AssignmentsControl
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
        DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle rowStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle courseStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle dateStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle progressStyle = new DataGridViewCellStyle();
        DataGridViewCellStyle textStyle = new DataGridViewCellStyle();
        mainLayout = new TableLayoutPanel();
        titleLabel = new Label();
        toolbarLayout = new TableLayoutPanel();
        actionsLayout = new TableLayoutPanel();
        addButton = new Button();
        editButton = new Button();
        deleteButton = new Button();
        searchTextBox = new TextBox();
        filtersLayout = new TableLayoutPanel();
        courseFilterLabel = new Label();
        statusFilterLabel = new Label();
        priorityFilterLabel = new Label();
        sortLabel = new Label();
        courseFilterComboBox = new ComboBox();
        statusFilterComboBox = new ComboBox();
        priorityFilterComboBox = new ComboBox();
        sortComboBox = new ComboBox();
        assignmentsGrid = new DataGridView();
        doneColumn = new DataGridViewCheckBoxColumn();
        titleColumn = new DataGridViewTextBoxColumn();
        courseColumn = new DataGridViewTextBoxColumn();
        dueDateColumn = new DataGridViewTextBoxColumn();
        priorityColumn = new DataGridViewTextBoxColumn();
        categoryColumn = new DataGridViewTextBoxColumn();
        urgencyColumn = new DataGridViewTextBoxColumn();
        progressColumn = new DataGridViewTextBoxColumn();
        countLabel = new Label();
        mainLayout.SuspendLayout();
        toolbarLayout.SuspendLayout();
        actionsLayout.SuspendLayout();
        filtersLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)assignmentsGrid).BeginInit();
        SuspendLayout();
        //
        // mainLayout
        //
        mainLayout.ColumnCount = 1;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainLayout.Controls.Add(titleLabel, 0, 0);
        mainLayout.Controls.Add(toolbarLayout, 0, 1);
        mainLayout.Controls.Add(assignmentsGrid, 0, 2);
        mainLayout.Controls.Add(countLabel, 0, 3);
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.Margin = new Padding(0);
        mainLayout.Name = "mainLayout";
        mainLayout.RowCount = 4;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 116F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        mainLayout.TabIndex = 0;
        //
        // titleLabel
        //
        titleLabel.AutoSize = false;
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Font = new Font("Bahnschrift SemiBold", 24F, FontStyle.Regular, GraphicsUnit.Point);
        titleLabel.ForeColor = Color.FromArgb(15, 118, 110);
        titleLabel.Margin = new Padding(0);
        titleLabel.Name = "titleLabel";
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Assignments";
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // toolbarLayout
        //
        toolbarLayout.ColumnCount = 1;
        toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        toolbarLayout.Controls.Add(actionsLayout, 0, 0);
        toolbarLayout.Controls.Add(filtersLayout, 0, 1);
        toolbarLayout.Dock = DockStyle.Fill;
        toolbarLayout.Margin = new Padding(0);
        toolbarLayout.Name = "toolbarLayout";
        toolbarLayout.RowCount = 2;
        toolbarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        toolbarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
        toolbarLayout.TabIndex = 1;
        //
        // actionsLayout
        //
        actionsLayout.ColumnCount = 4;
        actionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 84F));
        actionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 84F));
        actionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 84F));
        actionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        actionsLayout.Controls.Add(addButton, 0, 0);
        actionsLayout.Controls.Add(editButton, 1, 0);
        actionsLayout.Controls.Add(deleteButton, 2, 0);
        actionsLayout.Controls.Add(searchTextBox, 3, 0);
        actionsLayout.Dock = DockStyle.Fill;
        actionsLayout.Margin = new Padding(0);
        actionsLayout.Name = "actionsLayout";
        actionsLayout.RowCount = 1;
        actionsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        actionsLayout.TabIndex = 0;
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
        addButton.Margin = new Padding(0, 0, 8, 8);
        addButton.Name = "addButton";
        addButton.TabIndex = 0;
        addButton.Text = "Add";
        addButton.UseVisualStyleBackColor = false;
        addButton.Click += AddButton_Click;
        //
        // editButton
        //
        editButton.BackColor = Color.White;
        editButton.Cursor = Cursors.Hand;
        editButton.Dock = DockStyle.Fill;
        editButton.FlatAppearance.BorderSize = 0;
        editButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 220, 227);
        editButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(231, 231, 235);
        editButton.FlatStyle = FlatStyle.Flat;
        editButton.ForeColor = Color.FromArgb(54, 54, 63);
        editButton.Margin = new Padding(0, 0, 8, 8);
        editButton.Name = "editButton";
        editButton.TabIndex = 1;
        editButton.Text = "Edit";
        editButton.UseVisualStyleBackColor = false;
        editButton.Click += EditButton_Click;
        //
        // deleteButton
        //
        deleteButton.BackColor = Color.White;
        deleteButton.Cursor = Cursors.Hand;
        deleteButton.Dock = DockStyle.Fill;
        deleteButton.FlatAppearance.BorderSize = 0;
        deleteButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 220, 227);
        deleteButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(231, 231, 235);
        deleteButton.FlatStyle = FlatStyle.Flat;
        deleteButton.ForeColor = Color.FromArgb(54, 54, 63);
        deleteButton.Margin = new Padding(0, 0, 8, 8);
        deleteButton.Name = "deleteButton";
        deleteButton.TabIndex = 2;
        deleteButton.Text = "Delete";
        deleteButton.UseVisualStyleBackColor = false;
        deleteButton.Click += DeleteButton_Click;
        //
        // searchTextBox
        //
        searchTextBox.AccessibleName = "Search assignments";
        searchTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        searchTextBox.Margin = new Padding(12, 0, 0, 8);
        searchTextBox.Name = "searchTextBox";
        searchTextBox.PlaceholderText = "Search assignments...";
        searchTextBox.TabIndex = 3;
        searchTextBox.TextChanged += SearchTextBox_TextChanged;
        //
        // filtersLayout
        //
        filtersLayout.ColumnCount = 4;
        filtersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        filtersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        filtersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        filtersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        filtersLayout.Controls.Add(courseFilterLabel, 0, 0);
        filtersLayout.Controls.Add(statusFilterLabel, 1, 0);
        filtersLayout.Controls.Add(priorityFilterLabel, 2, 0);
        filtersLayout.Controls.Add(sortLabel, 3, 0);
        filtersLayout.Controls.Add(courseFilterComboBox, 0, 1);
        filtersLayout.Controls.Add(statusFilterComboBox, 1, 1);
        filtersLayout.Controls.Add(priorityFilterComboBox, 2, 1);
        filtersLayout.Controls.Add(sortComboBox, 3, 1);
        filtersLayout.Dock = DockStyle.Fill;
        filtersLayout.Margin = new Padding(0);
        filtersLayout.Name = "filtersLayout";
        filtersLayout.RowCount = 2;
        filtersLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        filtersLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        filtersLayout.TabIndex = 1;
        //
        // courseFilterLabel
        //
        courseFilterLabel.Dock = DockStyle.Fill;
        courseFilterLabel.ForeColor = Color.FromArgb(75, 75, 85);
        courseFilterLabel.Margin = new Padding(0, 0, 12, 2);
        courseFilterLabel.Name = "courseFilterLabel";
        courseFilterLabel.TabIndex = 0;
        courseFilterLabel.Text = "Course";
        courseFilterLabel.TextAlign = ContentAlignment.BottomLeft;
        //
        // statusFilterLabel
        //
        statusFilterLabel.Dock = DockStyle.Fill;
        statusFilterLabel.ForeColor = Color.FromArgb(75, 75, 85);
        statusFilterLabel.Margin = new Padding(0, 0, 12, 2);
        statusFilterLabel.Name = "statusFilterLabel";
        statusFilterLabel.TabIndex = 1;
        statusFilterLabel.Text = "Status";
        statusFilterLabel.TextAlign = ContentAlignment.BottomLeft;
        //
        // priorityFilterLabel
        //
        priorityFilterLabel.Dock = DockStyle.Fill;
        priorityFilterLabel.ForeColor = Color.FromArgb(75, 75, 85);
        priorityFilterLabel.Margin = new Padding(0, 0, 12, 2);
        priorityFilterLabel.Name = "priorityFilterLabel";
        priorityFilterLabel.TabIndex = 2;
        priorityFilterLabel.Text = "Priority";
        priorityFilterLabel.TextAlign = ContentAlignment.BottomLeft;
        //
        // sortLabel
        //
        sortLabel.Dock = DockStyle.Fill;
        sortLabel.ForeColor = Color.FromArgb(75, 75, 85);
        sortLabel.Margin = new Padding(0, 0, 0, 2);
        sortLabel.Name = "sortLabel";
        sortLabel.TabIndex = 3;
        sortLabel.Text = "Sort";
        sortLabel.TextAlign = ContentAlignment.BottomLeft;
        //
        // courseFilterComboBox
        //
        courseFilterComboBox.AccessibleName = "Course filter";
        courseFilterComboBox.Dock = DockStyle.Fill;
        courseFilterComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        courseFilterComboBox.DropDownWidth = 320;
        courseFilterComboBox.FormattingEnabled = true;
        courseFilterComboBox.Margin = new Padding(0, 2, 12, 8);
        courseFilterComboBox.Name = "courseFilterComboBox";
        courseFilterComboBox.TabIndex = 4;
        courseFilterComboBox.SelectedIndexChanged += Filters_SelectedIndexChanged;
        //
        // statusFilterComboBox
        //
        statusFilterComboBox.AccessibleName = "Status filter";
        statusFilterComboBox.Dock = DockStyle.Fill;
        statusFilterComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        statusFilterComboBox.FormattingEnabled = true;
        statusFilterComboBox.Margin = new Padding(0, 2, 12, 8);
        statusFilterComboBox.Name = "statusFilterComboBox";
        statusFilterComboBox.TabIndex = 5;
        statusFilterComboBox.SelectedIndexChanged += Filters_SelectedIndexChanged;
        //
        // priorityFilterComboBox
        //
        priorityFilterComboBox.AccessibleName = "Priority filter";
        priorityFilterComboBox.Dock = DockStyle.Fill;
        priorityFilterComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        priorityFilterComboBox.FormattingEnabled = true;
        priorityFilterComboBox.Margin = new Padding(0, 2, 12, 8);
        priorityFilterComboBox.Name = "priorityFilterComboBox";
        priorityFilterComboBox.TabIndex = 6;
        priorityFilterComboBox.SelectedIndexChanged += Filters_SelectedIndexChanged;
        //
        // sortComboBox
        //
        sortComboBox.AccessibleName = "Assignment sort order";
        sortComboBox.Dock = DockStyle.Fill;
        sortComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        sortComboBox.FormattingEnabled = true;
        sortComboBox.Margin = new Padding(0, 2, 0, 8);
        sortComboBox.Name = "sortComboBox";
        sortComboBox.TabIndex = 7;
        sortComboBox.SelectedIndexChanged += Filters_SelectedIndexChanged;
        //
        // assignmentsGrid
        //
        assignmentsGrid.AllowUserToAddRows = false;
        assignmentsGrid.AllowUserToDeleteRows = false;
        assignmentsGrid.AllowUserToResizeRows = false;
        assignmentsGrid.AutoGenerateColumns = false;
        assignmentsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        assignmentsGrid.BackgroundColor = Color.White;
        assignmentsGrid.BorderStyle = BorderStyle.None;
        assignmentsGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        headerStyle.BackColor = Color.FromArgb(15, 118, 110);
        headerStyle.Font = new Font("Bahnschrift SemiBold", 10F, FontStyle.Regular, GraphicsUnit.Point);
        headerStyle.ForeColor = Color.White;
        headerStyle.Padding = Padding.Empty;
        headerStyle.SelectionBackColor = Color.FromArgb(15, 118, 110);
        headerStyle.SelectionForeColor = Color.White;
        assignmentsGrid.ColumnHeadersDefaultCellStyle = headerStyle;
        assignmentsGrid.ColumnHeadersHeight = 40;
        assignmentsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        assignmentsGrid.Columns.AddRange(new DataGridViewColumn[] {
            doneColumn, titleColumn, courseColumn, dueDateColumn,
            priorityColumn, categoryColumn, urgencyColumn, progressColumn });
        rowStyle.BackColor = Color.White;
        rowStyle.Font = new Font("Segoe UI Variable Text", 10F, FontStyle.Regular, GraphicsUnit.Point);
        rowStyle.ForeColor = Color.FromArgb(31, 41, 55);
        rowStyle.Padding = Padding.Empty;
        rowStyle.SelectionBackColor = Color.FromArgb(15, 118, 110);
        rowStyle.SelectionForeColor = Color.White;
        assignmentsGrid.DefaultCellStyle = rowStyle;
        assignmentsGrid.Dock = DockStyle.Fill;
        assignmentsGrid.EditMode = DataGridViewEditMode.EditProgrammatically;
        assignmentsGrid.EnableHeadersVisualStyles = false;
        assignmentsGrid.GridColor = Color.FromArgb(229, 229, 235);
        assignmentsGrid.Margin = new Padding(0);
        assignmentsGrid.MultiSelect = false;
        assignmentsGrid.Name = "assignmentsGrid";
        assignmentsGrid.ReadOnly = true;
        assignmentsGrid.RowHeadersVisible = false;
        assignmentsGrid.RowTemplate.MinimumHeight = 38;
        assignmentsGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        assignmentsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        assignmentsGrid.TabIndex = 2;
        assignmentsGrid.CellContentClick += AssignmentsGrid_CellContentClick;
        assignmentsGrid.CellDoubleClick += AssignmentsGrid_CellDoubleClick;
        assignmentsGrid.CellPainting += AssignmentsGrid_CellPainting;
        assignmentsGrid.DataError += AssignmentsGrid_DataError;
        assignmentsGrid.KeyDown += AssignmentsGrid_KeyDown;
        //
        // doneColumn
        //
        doneColumn.FalseValue = false;
        doneColumn.FillWeight = 7F;
        doneColumn.HeaderText = "Done";
        doneColumn.MinimumWidth = 46;
        doneColumn.Name = "doneColumn";
        doneColumn.ReadOnly = true;
        doneColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        doneColumn.TrueValue = true;
        //
        // titleColumn
        //
        textStyle.Padding = new Padding(4, 0, 4, 0);
        titleColumn.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
        titleColumn.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        titleColumn.FillWeight = 18F;
        titleColumn.HeaderText = "Title";
        titleColumn.MinimumWidth = 90;
        titleColumn.Name = "titleColumn";
        titleColumn.ReadOnly = true;
        titleColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // courseColumn
        //
        courseStyle.Padding = new Padding(24, 0, 0, 0);
        courseStyle.WrapMode = DataGridViewTriState.True;
        courseColumn.DefaultCellStyle = courseStyle;
        courseColumn.FillWeight = 17F;
        courseColumn.HeaderText = "Course";
        courseColumn.MinimumWidth = 90;
        courseColumn.Name = "courseColumn";
        courseColumn.ReadOnly = true;
        courseColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // dueDateColumn
        //
        dateStyle.Format = "dd MMM yyyy";
        dateStyle.Padding = new Padding(4, 0, 4, 0);
        dueDateColumn.DefaultCellStyle = dateStyle;
        dueDateColumn.FillWeight = 14F;
        dueDateColumn.HeaderText = "Due date";
        dueDateColumn.MinimumWidth = 90;
        dueDateColumn.Name = "dueDateColumn";
        dueDateColumn.ReadOnly = true;
        dueDateColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // priorityColumn
        //
        priorityColumn.DefaultCellStyle = textStyle;
        priorityColumn.FillWeight = 10F;
        priorityColumn.HeaderText = "Priority";
        priorityColumn.MinimumWidth = 65;
        priorityColumn.Name = "priorityColumn";
        priorityColumn.ReadOnly = true;
        priorityColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // categoryColumn
        //
        categoryColumn.DefaultCellStyle.Padding = new Padding(1, 0, 1, 0);
        categoryColumn.FillWeight = 11F;
        categoryColumn.HeaderText = "Category";
        categoryColumn.MinimumWidth = 75;
        categoryColumn.Name = "categoryColumn";
        categoryColumn.ReadOnly = true;
        categoryColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // urgencyColumn
        //
        urgencyColumn.DefaultCellStyle.Padding = new Padding(1, 0, 1, 0);
        urgencyColumn.FillWeight = 12F;
        urgencyColumn.HeaderText = "Urgency";
        urgencyColumn.MinimumWidth = 80;
        urgencyColumn.Name = "urgencyColumn";
        urgencyColumn.ReadOnly = true;
        urgencyColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // progressColumn
        //
        progressStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        progressStyle.Padding = new Padding(4, 0, 4, 0);
        progressColumn.DefaultCellStyle = progressStyle;
        progressColumn.FillWeight = 11F;
        progressColumn.HeaderText = "Progress";
        progressColumn.MinimumWidth = 65;
        progressColumn.Name = "progressColumn";
        progressColumn.ReadOnly = true;
        progressColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // countLabel
        //
        countLabel.Dock = DockStyle.Fill;
        countLabel.ForeColor = Color.FromArgb(95, 95, 105);
        countLabel.Margin = new Padding(0);
        countLabel.Name = "countLabel";
        countLabel.TabIndex = 3;
        countLabel.Text = "0 assignments shown";
        countLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // AssignmentsControl
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 245, 247);
        Controls.Add(mainLayout);
        Font = new Font("Segoe UI Variable Text", 10F, FontStyle.Regular, GraphicsUnit.Point);
        Name = "AssignmentsControl";
        Padding = new Padding(32);
        Size = new Size(900, 650);
        Load += AssignmentsControl_Load;
        VisibleChanged += AssignmentsControl_VisibleChanged;
        mainLayout.ResumeLayout(false);
        toolbarLayout.ResumeLayout(false);
        actionsLayout.ResumeLayout(false);
        actionsLayout.PerformLayout();
        filtersLayout.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)assignmentsGrid).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel mainLayout;
    private Label titleLabel;
    private TableLayoutPanel toolbarLayout;
    private TableLayoutPanel actionsLayout;
    private Button addButton;
    private Button editButton;
    private Button deleteButton;
    private TextBox searchTextBox;
    private TableLayoutPanel filtersLayout;
    private Label courseFilterLabel;
    private Label statusFilterLabel;
    private Label priorityFilterLabel;
    private Label sortLabel;
    private ComboBox courseFilterComboBox;
    private ComboBox statusFilterComboBox;
    private ComboBox priorityFilterComboBox;
    private ComboBox sortComboBox;
    private DataGridView assignmentsGrid;
    private DataGridViewCheckBoxColumn doneColumn;
    private DataGridViewTextBoxColumn titleColumn;
    private DataGridViewTextBoxColumn courseColumn;
    private DataGridViewTextBoxColumn dueDateColumn;
    private DataGridViewTextBoxColumn priorityColumn;
    private DataGridViewTextBoxColumn categoryColumn;
    private DataGridViewTextBoxColumn urgencyColumn;
    private DataGridViewTextBoxColumn progressColumn;
    private Label countLabel;
}
