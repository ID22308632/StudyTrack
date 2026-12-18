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
        DataGridViewCellStyle dateStyle = new DataGridViewCellStyle();
        mainLayout = new TableLayoutPanel();
        titleLabel = new Label();
        addButton = new Button();
        filtersLayout = new TableLayoutPanel();
        searchCard = new CardPanel();
        searchTextBox = new TextBox();
        searchIcon = new IconBadge();
        courseFilterComboBox = new ComboBox();
        statusFilterComboBox = new ComboBox();
        priorityFilterComboBox = new ComboBox();
        sortComboBox = new ComboBox();
        listCard = new CardPanel();
        gridPanel = new Panel();
        assignmentsGrid = new DataGridView();
        doneColumn = new DataGridViewCheckBoxColumn();
        titleColumn = new DataGridViewTextBoxColumn();
        courseColumn = new DataGridViewTextBoxColumn();
        dueDateColumn = new DataGridViewTextBoxColumn();
        priorityColumn = new DataGridViewTextBoxColumn();
        urgencyColumn = new DataGridViewTextBoxColumn();
        progressColumn = new DataGridViewTextBoxColumn();
        emptyLabel = new Label();
        listHeaderPanel = new Panel();
        countLabel = new Label();
        actionsPanel = new FlowLayoutPanel();
        editButton = new Button();
        deleteButton = new Button();
        mainLayout.SuspendLayout();
        filtersLayout.SuspendLayout();
        searchCard.SuspendLayout();
        listCard.SuspendLayout();
        gridPanel.SuspendLayout();
        listHeaderPanel.SuspendLayout();
        actionsPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)assignmentsGrid).BeginInit();
        SuspendLayout();
        //
        // mainLayout: title and Add button, then search and filters, then the list card.
        //
        mainLayout.ColumnCount = 2;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170F));
        mainLayout.Controls.Add(titleLabel, 0, 0);
        mainLayout.Controls.Add(addButton, 1, 0);
        mainLayout.Controls.Add(filtersLayout, 0, 1);
        mainLayout.Controls.Add(listCard, 0, 2);
        mainLayout.SetColumnSpan(filtersLayout, 2);
        mainLayout.SetColumnSpan(listCard, 2);
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.Margin = new Padding(0);
        mainLayout.Name = "mainLayout";
        mainLayout.RowCount = 3;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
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
        // addButton
        //
        addButton.Anchor = AnchorStyles.Right;
        addButton.BackColor = Color.FromArgb(15, 118, 110);
        addButton.Cursor = Cursors.Hand;
        addButton.FlatAppearance.BorderSize = 0;
        addButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(17, 94, 89);
        addButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 138, 128);
        addButton.FlatStyle = FlatStyle.Flat;
        addButton.ForeColor = Color.White;
        addButton.Margin = new Padding(0);
        addButton.Name = "addButton";
        addButton.Size = new Size(160, 38);
        addButton.TabIndex = 1;
        addButton.Text = "Add assignment";
        addButton.UseVisualStyleBackColor = false;
        addButton.Click += AddButton_Click;
        //
        // filtersLayout: the search box and four drop-downs in one row.
        //
        filtersLayout.ColumnCount = 5;
        filtersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
        filtersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17F));
        filtersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17F));
        filtersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17F));
        filtersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17F));
        filtersLayout.Controls.Add(searchCard, 0, 0);
        filtersLayout.Controls.Add(courseFilterComboBox, 1, 0);
        filtersLayout.Controls.Add(statusFilterComboBox, 2, 0);
        filtersLayout.Controls.Add(priorityFilterComboBox, 3, 0);
        filtersLayout.Controls.Add(sortComboBox, 4, 0);
        filtersLayout.Dock = DockStyle.Fill;
        filtersLayout.Margin = new Padding(0, 0, 0, 8);
        filtersLayout.Name = "filtersLayout";
        filtersLayout.RowCount = 1;
        filtersLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        filtersLayout.TabIndex = 2;
        //
        // searchCard: a rounded white box holding the search icon and text box.
        //
        searchCard.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        searchCard.BackColor = Color.White;
        searchCard.Controls.Add(searchTextBox);
        searchCard.Controls.Add(searchIcon);
        searchCard.Cursor = Cursors.IBeam;
        searchCard.Margin = new Padding(0, 0, 12, 0);
        searchCard.Name = "searchCard";
        searchCard.Padding = new Padding(6, 8, 10, 4);
        searchCard.Size = new Size(260, 36);
        searchCard.TabIndex = 0;
        searchCard.Click += SearchCard_Click;
        //
        // searchIcon
        //
        searchIcon.Dock = DockStyle.Left;
        searchIcon.Glyph = "";
        searchIcon.Name = "searchIcon";
        searchIcon.ShowCircle = false;
        searchIcon.Size = new Size(26, 24);
        searchIcon.TabIndex = 0;
        searchIcon.Tone = Helpers.Tone.Neutral;
        searchIcon.Click += SearchCard_Click;
        //
        // searchTextBox
        //
        searchTextBox.AccessibleName = "Search assignments";
        searchTextBox.BorderStyle = BorderStyle.None;
        searchTextBox.Dock = DockStyle.Fill;
        searchTextBox.Margin = new Padding(0);
        searchTextBox.Name = "searchTextBox";
        searchTextBox.PlaceholderText = "Search assignments";
        searchTextBox.TabIndex = 1;
        searchTextBox.TextChanged += SearchTextBox_TextChanged;
        //
        // courseFilterComboBox
        //
        courseFilterComboBox.AccessibleName = "Course filter";
        courseFilterComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        courseFilterComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        courseFilterComboBox.DropDownWidth = 320;
        courseFilterComboBox.FormattingEnabled = true;
        courseFilterComboBox.Margin = new Padding(0, 0, 10, 0);
        courseFilterComboBox.Name = "courseFilterComboBox";
        courseFilterComboBox.TabIndex = 1;
        courseFilterComboBox.SelectedIndexChanged += Filters_SelectedIndexChanged;
        //
        // statusFilterComboBox
        //
        statusFilterComboBox.AccessibleName = "Status filter";
        statusFilterComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        statusFilterComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        statusFilterComboBox.FormattingEnabled = true;
        statusFilterComboBox.Margin = new Padding(0, 0, 10, 0);
        statusFilterComboBox.Name = "statusFilterComboBox";
        statusFilterComboBox.TabIndex = 2;
        statusFilterComboBox.SelectedIndexChanged += Filters_SelectedIndexChanged;
        //
        // priorityFilterComboBox
        //
        priorityFilterComboBox.AccessibleName = "Priority filter";
        priorityFilterComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        priorityFilterComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        priorityFilterComboBox.FormattingEnabled = true;
        priorityFilterComboBox.Margin = new Padding(0, 0, 10, 0);
        priorityFilterComboBox.Name = "priorityFilterComboBox";
        priorityFilterComboBox.TabIndex = 3;
        priorityFilterComboBox.SelectedIndexChanged += Filters_SelectedIndexChanged;
        //
        // sortComboBox
        //
        sortComboBox.AccessibleName = "Assignment sort order";
        sortComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        sortComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        sortComboBox.DropDownWidth = 180;
        sortComboBox.FormattingEnabled = true;
        sortComboBox.Margin = new Padding(0);
        sortComboBox.Name = "sortComboBox";
        sortComboBox.TabIndex = 4;
        sortComboBox.SelectedIndexChanged += Filters_SelectedIndexChanged;
        //
        // listCard: the count, Edit and Delete, and the list itself.
        //
        listCard.BackColor = Color.White;
        listCard.Controls.Add(gridPanel);
        listCard.Controls.Add(listHeaderPanel);
        listCard.Dock = DockStyle.Fill;
        listCard.Margin = new Padding(0);
        listCard.Name = "listCard";
        listCard.Padding = new Padding(16, 6, 16, 12);
        listCard.TabIndex = 3;
        //
        // listHeaderPanel
        //
        listHeaderPanel.Controls.Add(countLabel);
        listHeaderPanel.Controls.Add(actionsPanel);
        listHeaderPanel.Dock = DockStyle.Top;
        listHeaderPanel.Name = "listHeaderPanel";
        listHeaderPanel.Size = new Size(600, 50);
        listHeaderPanel.TabIndex = 0;
        //
        // countLabel
        //
        countLabel.Dock = DockStyle.Fill;
        countLabel.Font = new Font("Bahnschrift SemiBold", 12F, FontStyle.Regular, GraphicsUnit.Point);
        countLabel.ForeColor = Color.FromArgb(31, 41, 55);
        countLabel.Margin = new Padding(0);
        countLabel.Name = "countLabel";
        countLabel.TabIndex = 0;
        countLabel.Text = "No assignments";
        countLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // actionsPanel
        //
        actionsPanel.Controls.Add(editButton);
        actionsPanel.Controls.Add(deleteButton);
        actionsPanel.Dock = DockStyle.Right;
        actionsPanel.Margin = new Padding(0);
        actionsPanel.Name = "actionsPanel";
        actionsPanel.Padding = new Padding(0, 9, 0, 0);
        actionsPanel.Size = new Size(176, 50);
        actionsPanel.TabIndex = 1;
        actionsPanel.WrapContents = false;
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
        editButton.TabIndex = 0;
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
        deleteButton.TabIndex = 1;
        deleteButton.Text = "Delete";
        deleteButton.UseVisualStyleBackColor = false;
        deleteButton.Click += DeleteButton_Click;
        //
        // gridPanel: the list, or a short message when nothing matches.
        //
        gridPanel.Controls.Add(assignmentsGrid);
        gridPanel.Controls.Add(emptyLabel);
        gridPanel.Dock = DockStyle.Fill;
        gridPanel.Name = "gridPanel";
        gridPanel.TabIndex = 1;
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
        headerStyle.BackColor = Color.FromArgb(245, 245, 247);
        headerStyle.Font = new Font("Bahnschrift SemiBold", 10F, FontStyle.Regular, GraphicsUnit.Point);
        headerStyle.ForeColor = Color.FromArgb(55, 55, 65);
        headerStyle.Padding = new Padding(6, 0, 0, 0);
        headerStyle.SelectionBackColor = Color.FromArgb(245, 245, 247);
        headerStyle.SelectionForeColor = Color.FromArgb(55, 55, 65);
        assignmentsGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        assignmentsGrid.ColumnHeadersDefaultCellStyle = headerStyle;
        assignmentsGrid.ColumnHeadersHeight = 38;
        assignmentsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        assignmentsGrid.Columns.AddRange(new DataGridViewColumn[] {
            doneColumn, titleColumn, courseColumn, dueDateColumn,
            priorityColumn, urgencyColumn, progressColumn });
        rowStyle.BackColor = Color.White;
        rowStyle.Font = new Font("Segoe UI Variable Text", 10F, FontStyle.Regular, GraphicsUnit.Point);
        rowStyle.ForeColor = Color.FromArgb(31, 41, 55);
        rowStyle.Padding = new Padding(6, 0, 4, 0);
        rowStyle.SelectionBackColor = Color.FromArgb(224, 242, 239);
        rowStyle.SelectionForeColor = Color.FromArgb(31, 41, 55);
        rowStyle.WrapMode = DataGridViewTriState.False;
        assignmentsGrid.DefaultCellStyle = rowStyle;
        assignmentsGrid.Dock = DockStyle.Fill;
        assignmentsGrid.EditMode = DataGridViewEditMode.EditProgrammatically;
        assignmentsGrid.EnableHeadersVisualStyles = false;
        assignmentsGrid.GridColor = Color.FromArgb(235, 235, 239);
        assignmentsGrid.Margin = new Padding(0);
        assignmentsGrid.MultiSelect = false;
        assignmentsGrid.Name = "assignmentsGrid";
        assignmentsGrid.ReadOnly = true;
        assignmentsGrid.RowHeadersVisible = false;
        assignmentsGrid.RowTemplate.Height = 54;
        assignmentsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        assignmentsGrid.TabIndex = 0;
        assignmentsGrid.CellContentClick += AssignmentsGrid_CellContentClick;
        assignmentsGrid.CellDoubleClick += AssignmentsGrid_CellDoubleClick;
        assignmentsGrid.CellPainting += AssignmentsGrid_CellPainting;
        assignmentsGrid.DataError += AssignmentsGrid_DataError;
        assignmentsGrid.KeyDown += AssignmentsGrid_KeyDown;
        //
        // doneColumn
        //
        doneColumn.FalseValue = false;
        doneColumn.FillWeight = 5F;
        doneColumn.HeaderText = "Done";
        doneColumn.MinimumWidth = 48;
        doneColumn.Name = "doneColumn";
        doneColumn.ReadOnly = true;
        doneColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        doneColumn.TrueValue = true;
        //
        // titleColumn: the title, with the category underneath (drawn in CellPainting).
        //
        titleColumn.FillWeight = 22F;
        titleColumn.HeaderText = "Assignment";
        titleColumn.MinimumWidth = 140;
        titleColumn.Name = "titleColumn";
        titleColumn.ReadOnly = true;
        titleColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // courseColumn: the course marker and name.
        //
        courseColumn.FillWeight = 16F;
        courseColumn.HeaderText = "Course";
        courseColumn.MinimumWidth = 96;
        courseColumn.Name = "courseColumn";
        courseColumn.ReadOnly = true;
        courseColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // dueDateColumn: the day, with the time underneath.
        //
        dateStyle.Format = "dd MMM yyyy HH:mm";
        dueDateColumn.DefaultCellStyle = dateStyle;
        dueDateColumn.FillWeight = 12F;
        dueDateColumn.HeaderText = "Due";
        dueDateColumn.MinimumWidth = 92;
        dueDateColumn.Name = "dueDateColumn";
        dueDateColumn.ReadOnly = true;
        dueDateColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // priorityColumn: a coloured dot and the priority.
        //
        priorityColumn.FillWeight = 10F;
        priorityColumn.HeaderText = "Priority";
        priorityColumn.MinimumWidth = 84;
        priorityColumn.Name = "priorityColumn";
        priorityColumn.ReadOnly = true;
        priorityColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // urgencyColumn: a coloured badge such as "Overdue" or "Completed".
        //
        urgencyColumn.FillWeight = 12F;
        urgencyColumn.HeaderText = "Status";
        urgencyColumn.MinimumWidth = 100;
        urgencyColumn.Name = "urgencyColumn";
        urgencyColumn.ReadOnly = true;
        urgencyColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // progressColumn: a small bar and the subtask percentage.
        //
        progressColumn.FillWeight = 11F;
        progressColumn.HeaderText = "Subtasks";
        progressColumn.MinimumWidth = 88;
        progressColumn.Name = "progressColumn";
        progressColumn.ReadOnly = true;
        progressColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        //
        // emptyLabel
        //
        emptyLabel.Dock = DockStyle.Fill;
        emptyLabel.ForeColor = Color.FromArgb(90, 90, 100);
        emptyLabel.Name = "emptyLabel";
        emptyLabel.TabIndex = 1;
        emptyLabel.Text = "No assignments yet. Use Add assignment to create one.";
        emptyLabel.TextAlign = ContentAlignment.MiddleCenter;
        emptyLabel.Visible = false;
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
        ((System.ComponentModel.ISupportInitialize)assignmentsGrid).EndInit();
        actionsPanel.ResumeLayout(false);
        actionsPanel.PerformLayout();
        listHeaderPanel.ResumeLayout(false);
        gridPanel.ResumeLayout(false);
        listCard.ResumeLayout(false);
        searchCard.ResumeLayout(false);
        searchCard.PerformLayout();
        filtersLayout.ResumeLayout(false);
        mainLayout.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel mainLayout;
    private Label titleLabel;
    private Button addButton;
    private TableLayoutPanel filtersLayout;
    private CardPanel searchCard;
    private IconBadge searchIcon;
    private TextBox searchTextBox;
    private ComboBox courseFilterComboBox;
    private ComboBox statusFilterComboBox;
    private ComboBox priorityFilterComboBox;
    private ComboBox sortComboBox;
    private CardPanel listCard;
    private Panel listHeaderPanel;
    private Label countLabel;
    private FlowLayoutPanel actionsPanel;
    private Button editButton;
    private Button deleteButton;
    private Panel gridPanel;
    private DataGridView assignmentsGrid;
    private DataGridViewCheckBoxColumn doneColumn;
    private DataGridViewTextBoxColumn titleColumn;
    private DataGridViewTextBoxColumn courseColumn;
    private DataGridViewTextBoxColumn dueDateColumn;
    private DataGridViewTextBoxColumn priorityColumn;
    private DataGridViewTextBoxColumn urgencyColumn;
    private DataGridViewTextBoxColumn progressColumn;
    private Label emptyLabel;
}
