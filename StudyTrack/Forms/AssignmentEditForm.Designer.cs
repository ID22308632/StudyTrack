namespace StudyTrack.Forms;

partial class AssignmentEditForm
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
    /// Required method for Designer support. Edit the layout with the Designer.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        mainLayout = new TableLayoutPanel();
        fieldsLayout = new TableLayoutPanel();
        titleLabel = new Label();
        descriptionLabel = new Label();
        courseLabel = new Label();
        dueLabel = new Label();
        priorityLabel = new Label();
        categoryLabel = new Label();
        statusLabel = new Label();
        estimatedHoursLabel = new Label();
        titleTextBox = new TextBox();
        descriptionTextBox = new TextBox();
        courseComboBox = new ComboBox();
        dueLayout = new TableLayoutPanel();
        dueDateLabel = new Label();
        dueTimeLabel = new Label();
        dueDatePicker = new DateTimePicker();
        dueTimePicker = new DateTimePicker();
        priorityComboBox = new ComboBox();
        categoryComboBox = new ComboBox();
        statusComboBox = new ComboBox();
        estimatedHoursNumeric = new NumericUpDown();
        replaceHoursCheckBox = new CheckBox();
        subTasksGroupBox = new GroupBox();
        subTasksLayout = new TableLayoutPanel();
        subTasksCheckedListBox = new CheckedListBox();
        addSubTaskLayout = new TableLayoutPanel();
        newSubTaskTextBox = new TextBox();
        addSubTaskButton = new Button();
        removeSubTaskButton = new Button();
        buttonsPanel = new FlowLayoutPanel();
        saveButton = new Button();
        cancelButton = new Button();
        errorProvider = new ErrorProvider(components);
        mainLayout.SuspendLayout();
        fieldsLayout.SuspendLayout();
        dueLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)estimatedHoursNumeric).BeginInit();
        subTasksGroupBox.SuspendLayout();
        subTasksLayout.SuspendLayout();
        addSubTaskLayout.SuspendLayout();
        buttonsPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        SuspendLayout();
        //
        // mainLayout
        //
        mainLayout.ColumnCount = 2;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
        mainLayout.Controls.Add(fieldsLayout, 0, 0);
        mainLayout.Controls.Add(subTasksGroupBox, 1, 0);
        mainLayout.Controls.Add(buttonsPanel, 0, 1);
        mainLayout.SetColumnSpan(buttonsPanel, 2);
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.Margin = new Padding(0);
        mainLayout.Name = "mainLayout";
        mainLayout.RowCount = 2;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        mainLayout.TabIndex = 0;
        //
        // fieldsLayout
        //
        fieldsLayout.ColumnCount = 2;
        fieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
        fieldsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        fieldsLayout.Controls.Add(titleLabel, 0, 0);
        fieldsLayout.Controls.Add(titleTextBox, 1, 0);
        fieldsLayout.Controls.Add(descriptionLabel, 0, 1);
        fieldsLayout.Controls.Add(descriptionTextBox, 1, 1);
        fieldsLayout.Controls.Add(courseLabel, 0, 2);
        fieldsLayout.Controls.Add(courseComboBox, 1, 2);
        fieldsLayout.Controls.Add(dueLabel, 0, 3);
        fieldsLayout.Controls.Add(dueLayout, 1, 3);
        fieldsLayout.Controls.Add(priorityLabel, 0, 4);
        fieldsLayout.Controls.Add(priorityComboBox, 1, 4);
        fieldsLayout.Controls.Add(categoryLabel, 0, 5);
        fieldsLayout.Controls.Add(categoryComboBox, 1, 5);
        fieldsLayout.Controls.Add(statusLabel, 0, 6);
        fieldsLayout.Controls.Add(statusComboBox, 1, 6);
        fieldsLayout.Controls.Add(estimatedHoursLabel, 0, 7);
        fieldsLayout.Controls.Add(estimatedHoursNumeric, 1, 7);
        fieldsLayout.Controls.Add(replaceHoursCheckBox, 0, 8);
        fieldsLayout.SetColumnSpan(replaceHoursCheckBox, 2);
        fieldsLayout.Dock = DockStyle.Fill;
        fieldsLayout.Margin = new Padding(0);
        fieldsLayout.Name = "fieldsLayout";
        fieldsLayout.RowCount = 9;
        fieldsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        fieldsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 120F));
        fieldsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        fieldsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
        fieldsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        fieldsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        fieldsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        fieldsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        fieldsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        fieldsLayout.TabIndex = 0;
        //
        // titleLabel
        //
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Margin = new Padding(0, 0, 8, 0);
        titleLabel.Name = "titleLabel";
        titleLabel.Text = "Title";
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // titleTextBox
        //
        titleTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        titleTextBox.Margin = new Padding(0, 6, 20, 6);
        titleTextBox.Name = "titleTextBox";
        titleTextBox.TabIndex = 0;
        titleTextBox.TextChanged += FormField_Changed;
        //
        // descriptionLabel
        //
        descriptionLabel.Dock = DockStyle.Fill;
        descriptionLabel.Margin = new Padding(0, 8, 8, 0);
        descriptionLabel.Name = "descriptionLabel";
        descriptionLabel.Text = "Description";
        descriptionLabel.TextAlign = ContentAlignment.TopLeft;
        //
        // descriptionTextBox
        //
        descriptionTextBox.AcceptsReturn = true;
        descriptionTextBox.Dock = DockStyle.Fill;
        descriptionTextBox.Margin = new Padding(0, 4, 20, 8);
        descriptionTextBox.Multiline = true;
        descriptionTextBox.Name = "descriptionTextBox";
        descriptionTextBox.ScrollBars = ScrollBars.Vertical;
        descriptionTextBox.TabIndex = 1;
        descriptionTextBox.TextChanged += FormField_Changed;
        //
        // courseLabel
        //
        courseLabel.Dock = DockStyle.Fill;
        courseLabel.Margin = new Padding(0, 0, 8, 0);
        courseLabel.Name = "courseLabel";
        courseLabel.Text = "Course";
        courseLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // courseComboBox
        //
        courseComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        courseComboBox.DisplayMember = "Name";
        courseComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        courseComboBox.DropDownWidth = 340;
        courseComboBox.FormattingEnabled = true;
        courseComboBox.Margin = new Padding(0, 4, 20, 8);
        courseComboBox.Name = "courseComboBox";
        courseComboBox.TabIndex = 2;
        courseComboBox.ValueMember = "Id";
        courseComboBox.SelectedIndexChanged += FormField_Changed;
        //
        // dueLabel
        //
        dueLabel.Dock = DockStyle.Fill;
        dueLabel.Margin = new Padding(0, 0, 8, 0);
        dueLabel.Name = "dueLabel";
        dueLabel.Text = "Due";
        dueLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // dueLayout
        //
        dueLayout.ColumnCount = 2;
        dueLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        dueLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        dueLayout.Controls.Add(dueDateLabel, 0, 0);
        dueLayout.Controls.Add(dueTimeLabel, 1, 0);
        dueLayout.Controls.Add(dueDatePicker, 0, 1);
        dueLayout.Controls.Add(dueTimePicker, 1, 1);
        dueLayout.Dock = DockStyle.Fill;
        dueLayout.Margin = new Padding(0);
        dueLayout.Name = "dueLayout";
        dueLayout.RowCount = 2;
        dueLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        dueLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        dueLayout.TabIndex = 3;
        //
        // dueDateLabel
        //
        dueDateLabel.Dock = DockStyle.Fill;
        dueDateLabel.Margin = new Padding(0, 0, 20, 0);
        dueDateLabel.Name = "dueDateLabel";
        dueDateLabel.Text = "Date";
        dueDateLabel.TextAlign = ContentAlignment.BottomLeft;
        //
        // dueTimeLabel
        //
        dueTimeLabel.Dock = DockStyle.Fill;
        dueTimeLabel.Margin = new Padding(0, 0, 20, 0);
        dueTimeLabel.Name = "dueTimeLabel";
        dueTimeLabel.Text = "Time";
        dueTimeLabel.TextAlign = ContentAlignment.BottomLeft;
        //
        // dueDatePicker
        //
        dueDatePicker.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        dueDatePicker.Format = DateTimePickerFormat.Short;
        dueDatePicker.Margin = new Padding(0, 2, 20, 8);
        dueDatePicker.Name = "dueDatePicker";
        dueDatePicker.TabIndex = 0;
        dueDatePicker.ValueChanged += FormField_Changed;
        //
        // dueTimePicker
        //
        dueTimePicker.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        dueTimePicker.CustomFormat = "HH:mm";
        dueTimePicker.Format = DateTimePickerFormat.Custom;
        dueTimePicker.Margin = new Padding(0, 2, 20, 8);
        dueTimePicker.Name = "dueTimePicker";
        dueTimePicker.ShowUpDown = true;
        dueTimePicker.TabIndex = 1;
        dueTimePicker.ValueChanged += FormField_Changed;
        //
        // priorityLabel
        //
        priorityLabel.Dock = DockStyle.Fill;
        priorityLabel.Margin = new Padding(0, 0, 8, 0);
        priorityLabel.Name = "priorityLabel";
        priorityLabel.Text = "Priority";
        priorityLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // priorityComboBox
        //
        priorityComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        priorityComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        priorityComboBox.FormattingEnabled = true;
        priorityComboBox.Margin = new Padding(0, 4, 20, 8);
        priorityComboBox.Name = "priorityComboBox";
        priorityComboBox.TabIndex = 4;
        priorityComboBox.SelectedIndexChanged += FormField_Changed;
        //
        // categoryLabel
        //
        categoryLabel.Dock = DockStyle.Fill;
        categoryLabel.Margin = new Padding(0, 0, 8, 0);
        categoryLabel.Name = "categoryLabel";
        categoryLabel.Text = "Category";
        categoryLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // categoryComboBox
        //
        categoryComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        categoryComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        categoryComboBox.FormattingEnabled = true;
        categoryComboBox.Margin = new Padding(0, 4, 20, 8);
        categoryComboBox.Name = "categoryComboBox";
        categoryComboBox.TabIndex = 5;
        categoryComboBox.SelectedIndexChanged += FormField_Changed;
        //
        // statusLabel
        //
        statusLabel.Dock = DockStyle.Fill;
        statusLabel.Margin = new Padding(0, 0, 8, 0);
        statusLabel.Name = "statusLabel";
        statusLabel.Text = "Status";
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // statusComboBox
        //
        statusComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        statusComboBox.FormattingEnabled = true;
        statusComboBox.Margin = new Padding(0, 4, 20, 8);
        statusComboBox.Name = "statusComboBox";
        statusComboBox.TabIndex = 6;
        statusComboBox.SelectedIndexChanged += FormField_Changed;
        //
        // estimatedHoursLabel
        //
        estimatedHoursLabel.Dock = DockStyle.Fill;
        estimatedHoursLabel.Margin = new Padding(0, 0, 8, 0);
        estimatedHoursLabel.Name = "estimatedHoursLabel";
        estimatedHoursLabel.Text = "Estimated hours";
        estimatedHoursLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // estimatedHoursNumeric
        //
        estimatedHoursNumeric.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        estimatedHoursNumeric.DecimalPlaces = 1;
        estimatedHoursNumeric.Increment = 0.5M;
        estimatedHoursNumeric.Margin = new Padding(0, 4, 20, 8);
        estimatedHoursNumeric.Minimum = 0M;
        estimatedHoursNumeric.Name = "estimatedHoursNumeric";
        estimatedHoursNumeric.TabIndex = 7;
        estimatedHoursNumeric.ValueChanged += FormField_Changed;
        //
        // replaceHoursCheckBox
        //
        replaceHoursCheckBox.AutoSize = true;
        replaceHoursCheckBox.Name = "replaceHoursCheckBox";
        replaceHoursCheckBox.TabIndex = 8;
        replaceHoursCheckBox.Text = "Replace the invalid stored estimate with the hours above";
        replaceHoursCheckBox.Visible = false;
        replaceHoursCheckBox.CheckedChanged += FormField_Changed;
        //
        // subTasksGroupBox
        //
        subTasksGroupBox.Controls.Add(subTasksLayout);
        subTasksGroupBox.Dock = DockStyle.Fill;
        subTasksGroupBox.Font = new Font("Bahnschrift SemiBold", 10F, FontStyle.Regular, GraphicsUnit.Point);
        subTasksGroupBox.Margin = new Padding(16, 0, 0, 0);
        subTasksGroupBox.Name = "subTasksGroupBox";
        subTasksGroupBox.Padding = new Padding(12);
        subTasksGroupBox.TabIndex = 1;
        subTasksGroupBox.TabStop = false;
        subTasksGroupBox.Text = "Subtasks";
        //
        // subTasksLayout
        //
        subTasksLayout.ColumnCount = 1;
        subTasksLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        subTasksLayout.Controls.Add(subTasksCheckedListBox, 0, 0);
        subTasksLayout.Controls.Add(addSubTaskLayout, 0, 1);
        subTasksLayout.Controls.Add(removeSubTaskButton, 0, 2);
        subTasksLayout.Dock = DockStyle.Fill;
        subTasksLayout.Margin = new Padding(0);
        subTasksLayout.Name = "subTasksLayout";
        subTasksLayout.RowCount = 3;
        subTasksLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        subTasksLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        subTasksLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        subTasksLayout.TabIndex = 0;
        //
        // subTasksCheckedListBox
        //
        subTasksCheckedListBox.CheckOnClick = true;
        subTasksCheckedListBox.DisplayMember = "Title";
        subTasksCheckedListBox.Dock = DockStyle.Fill;
        subTasksCheckedListBox.Font = new Font("Segoe UI Variable Text", 10F, FontStyle.Regular, GraphicsUnit.Point);
        subTasksCheckedListBox.FormattingEnabled = true;
        subTasksCheckedListBox.IntegralHeight = false;
        subTasksCheckedListBox.Margin = new Padding(0, 0, 0, 8);
        subTasksCheckedListBox.Name = "subTasksCheckedListBox";
        subTasksCheckedListBox.TabIndex = 0;
        subTasksCheckedListBox.ItemCheck += SubTasksCheckedListBox_ItemCheck;
        subTasksCheckedListBox.SelectedIndexChanged += SubTasksCheckedListBox_SelectedIndexChanged;
        //
        // addSubTaskLayout
        //
        addSubTaskLayout.ColumnCount = 2;
        addSubTaskLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        addSubTaskLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 66F));
        addSubTaskLayout.Controls.Add(newSubTaskTextBox, 0, 0);
        addSubTaskLayout.Controls.Add(addSubTaskButton, 1, 0);
        addSubTaskLayout.Dock = DockStyle.Fill;
        addSubTaskLayout.Margin = new Padding(0);
        addSubTaskLayout.Name = "addSubTaskLayout";
        addSubTaskLayout.RowCount = 1;
        addSubTaskLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        addSubTaskLayout.TabIndex = 1;
        //
        // newSubTaskTextBox
        //
        newSubTaskTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        newSubTaskTextBox.Font = new Font("Segoe UI Variable Text", 10F, FontStyle.Regular, GraphicsUnit.Point);
        newSubTaskTextBox.Margin = new Padding(0, 4, 20, 8);
        newSubTaskTextBox.Name = "newSubTaskTextBox";
        newSubTaskTextBox.PlaceholderText = "New subtask";
        newSubTaskTextBox.TabIndex = 0;
        newSubTaskTextBox.TextChanged += NewSubTaskTextBox_TextChanged;
        //
        // addSubTaskButton
        //
        addSubTaskButton.BackColor = Color.FromArgb(15, 118, 110);
        addSubTaskButton.Cursor = Cursors.Hand;
        addSubTaskButton.Dock = DockStyle.Fill;
        addSubTaskButton.FlatAppearance.BorderSize = 0;
        addSubTaskButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(17, 94, 89);
        addSubTaskButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 138, 128);
        addSubTaskButton.FlatStyle = FlatStyle.Flat;
        addSubTaskButton.Font = new Font("Segoe UI Variable Text", 10F, FontStyle.Regular, GraphicsUnit.Point);
        addSubTaskButton.ForeColor = Color.White;
        addSubTaskButton.Margin = new Padding(0, 4, 0, 8);
        addSubTaskButton.Name = "addSubTaskButton";
        addSubTaskButton.TabIndex = 1;
        addSubTaskButton.Text = "Add";
        addSubTaskButton.UseVisualStyleBackColor = false;
        addSubTaskButton.Click += AddSubTaskButton_Click;
        //
        // removeSubTaskButton
        //
        removeSubTaskButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        removeSubTaskButton.BackColor = Color.White;
        removeSubTaskButton.Cursor = Cursors.Hand;
        removeSubTaskButton.Enabled = false;
        removeSubTaskButton.FlatAppearance.BorderSize = 0;
        removeSubTaskButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 220, 227);
        removeSubTaskButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(231, 231, 235);
        removeSubTaskButton.FlatStyle = FlatStyle.Flat;
        removeSubTaskButton.Font = new Font("Segoe UI Variable Text", 10F, FontStyle.Regular, GraphicsUnit.Point);
        removeSubTaskButton.ForeColor = Color.FromArgb(54, 54, 63);
        removeSubTaskButton.Margin = new Padding(0, 2, 0, 0);
        removeSubTaskButton.Name = "removeSubTaskButton";
        removeSubTaskButton.Size = new Size(90, 30);
        removeSubTaskButton.TabIndex = 2;
        removeSubTaskButton.Text = "Remove";
        removeSubTaskButton.UseVisualStyleBackColor = false;
        removeSubTaskButton.Click += RemoveSubTaskButton_Click;
        //
        // buttonsPanel
        //
        buttonsPanel.Controls.Add(cancelButton);
        buttonsPanel.Controls.Add(saveButton);
        buttonsPanel.Dock = DockStyle.Fill;
        buttonsPanel.FlowDirection = FlowDirection.RightToLeft;
        buttonsPanel.Margin = new Padding(0, 12, 0, 0);
        buttonsPanel.Name = "buttonsPanel";
        buttonsPanel.TabIndex = 2;
        buttonsPanel.WrapContents = false;
        //
        // saveButton
        //
        saveButton.BackColor = Color.FromArgb(15, 118, 110);
        saveButton.Cursor = Cursors.Hand;
        saveButton.FlatAppearance.BorderSize = 0;
        saveButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(17, 94, 89);
        saveButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 138, 128);
        saveButton.FlatStyle = FlatStyle.Flat;
        saveButton.ForeColor = Color.White;
        saveButton.Margin = new Padding(0, 0, 8, 0);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(100, 34);
        saveButton.TabIndex = 0;
        saveButton.Text = "Save";
        saveButton.UseVisualStyleBackColor = false;
        saveButton.Click += SaveButton_Click;
        //
        // cancelButton
        //
        cancelButton.BackColor = Color.White;
        cancelButton.CausesValidation = false;
        cancelButton.Cursor = Cursors.Hand;
        cancelButton.DialogResult = DialogResult.Cancel;
        cancelButton.FlatAppearance.BorderSize = 0;
        cancelButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 220, 227);
        cancelButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(231, 231, 235);
        cancelButton.FlatStyle = FlatStyle.Flat;
        cancelButton.ForeColor = Color.FromArgb(54, 54, 63);
        cancelButton.Margin = new Padding(0);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(100, 34);
        cancelButton.TabIndex = 1;
        cancelButton.Text = "Cancel";
        cancelButton.UseVisualStyleBackColor = false;
        //
        // errorProvider
        //
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        errorProvider.SetIconPadding(titleTextBox, 3);
        errorProvider.SetIconPadding(descriptionTextBox, 3);
        errorProvider.SetIconPadding(courseComboBox, 3);
        errorProvider.SetIconPadding(dueDatePicker, 3);
        errorProvider.SetIconPadding(dueTimePicker, 3);
        errorProvider.SetIconPadding(priorityComboBox, 3);
        errorProvider.SetIconPadding(categoryComboBox, 3);
        errorProvider.SetIconPadding(statusComboBox, 3);
        errorProvider.SetIconPadding(estimatedHoursNumeric, 3);
        errorProvider.SetIconPadding(newSubTaskTextBox, 3);
        //
        // AssignmentEditForm
        //
        AcceptButton = saveButton;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 245, 247);
        CancelButton = cancelButton;
        ClientSize = new Size(880, 620);
        Controls.Add(mainLayout);
        Font = new Font("Segoe UI Variable Text", 10F, FontStyle.Regular, GraphicsUnit.Point);
        ForeColor = Color.FromArgb(31, 41, 55);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "AssignmentEditForm";
        Padding = new Padding(24);
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Add Assignment";
        mainLayout.ResumeLayout(false);
        fieldsLayout.ResumeLayout(false);
        fieldsLayout.PerformLayout();
        dueLayout.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)estimatedHoursNumeric).EndInit();
        subTasksGroupBox.ResumeLayout(false);
        subTasksLayout.ResumeLayout(false);
        addSubTaskLayout.ResumeLayout(false);
        addSubTaskLayout.PerformLayout();
        buttonsPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel mainLayout;
    private TableLayoutPanel fieldsLayout;
    private Label titleLabel;
    private Label descriptionLabel;
    private Label courseLabel;
    private Label dueLabel;
    private Label priorityLabel;
    private Label categoryLabel;
    private Label statusLabel;
    private Label estimatedHoursLabel;
    private TextBox titleTextBox;
    private TextBox descriptionTextBox;
    private ComboBox courseComboBox;
    private TableLayoutPanel dueLayout;
    private Label dueDateLabel;
    private Label dueTimeLabel;
    private DateTimePicker dueDatePicker;
    private DateTimePicker dueTimePicker;
    private ComboBox priorityComboBox;
    private ComboBox categoryComboBox;
    private ComboBox statusComboBox;
    private NumericUpDown estimatedHoursNumeric;
    private CheckBox replaceHoursCheckBox;
    private GroupBox subTasksGroupBox;
    private TableLayoutPanel subTasksLayout;
    private CheckedListBox subTasksCheckedListBox;
    private TableLayoutPanel addSubTaskLayout;
    private TextBox newSubTaskTextBox;
    private Button addSubTaskButton;
    private Button removeSubTaskButton;
    private FlowLayoutPanel buttonsPanel;
    private Button saveButton;
    private Button cancelButton;
    private ErrorProvider errorProvider;
}
