namespace StudyTrack.Forms;

partial class CourseEditForm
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
        nameLabel = new Label();
        codeLabel = new Label();
        instructorLabel = new Label();
        creditsLabel = new Label();
        colorLabel = new Label();
        nameTextBox = new TextBox();
        codeTextBox = new TextBox();
        instructorTextBox = new TextBox();
        creditsNumeric = new NumericUpDown();
        colorButton = new Button();
        buttonsPanel = new FlowLayoutPanel();
        saveButton = new Button();
        cancelButton = new Button();
        colorDialog = new ColorDialog();
        components.Add(colorDialog);
        errorProvider = new ErrorProvider(components);
        mainLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)creditsNumeric).BeginInit();
        buttonsPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        SuspendLayout();
        //
        // mainLayout
        //
        mainLayout.ColumnCount = 2;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainLayout.Controls.Add(nameLabel, 0, 0);
        mainLayout.Controls.Add(nameTextBox, 1, 0);
        mainLayout.Controls.Add(codeLabel, 0, 1);
        mainLayout.Controls.Add(codeTextBox, 1, 1);
        mainLayout.Controls.Add(instructorLabel, 0, 2);
        mainLayout.Controls.Add(instructorTextBox, 1, 2);
        mainLayout.Controls.Add(creditsLabel, 0, 3);
        mainLayout.Controls.Add(creditsNumeric, 1, 3);
        mainLayout.Controls.Add(colorLabel, 0, 4);
        mainLayout.Controls.Add(colorButton, 1, 4);
        mainLayout.Controls.Add(buttonsPanel, 0, 6);
        mainLayout.SetColumnSpan(buttonsPanel, 2);
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.Margin = new Padding(0);
        mainLayout.Name = "mainLayout";
        mainLayout.RowCount = 7;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        mainLayout.TabIndex = 0;
        //
        // nameLabel
        //
        nameLabel.Dock = DockStyle.Fill;
        nameLabel.Margin = new Padding(0, 0, 8, 0);
        nameLabel.Name = "nameLabel";
        nameLabel.Text = "Name";
        nameLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // nameTextBox
        //
        nameTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        nameTextBox.Margin = new Padding(0, 6, 20, 6);
        nameTextBox.Name = "nameTextBox";
        nameTextBox.TabIndex = 0;
        nameTextBox.TextChanged += FormField_Changed;
        //
        // codeLabel
        //
        codeLabel.Dock = DockStyle.Fill;
        codeLabel.Margin = new Padding(0, 0, 8, 0);
        codeLabel.Name = "codeLabel";
        codeLabel.Text = "Code";
        codeLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // codeTextBox
        //
        codeTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        codeTextBox.Margin = new Padding(0, 6, 20, 6);
        codeTextBox.Name = "codeTextBox";
        codeTextBox.TabIndex = 1;
        codeTextBox.TextChanged += FormField_Changed;
        //
        // instructorLabel
        //
        instructorLabel.Dock = DockStyle.Fill;
        instructorLabel.Margin = new Padding(0, 0, 8, 0);
        instructorLabel.Name = "instructorLabel";
        instructorLabel.Text = "Instructor";
        instructorLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // instructorTextBox
        //
        instructorTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        instructorTextBox.Margin = new Padding(0, 6, 20, 6);
        instructorTextBox.Name = "instructorTextBox";
        instructorTextBox.TabIndex = 2;
        instructorTextBox.TextChanged += FormField_Changed;
        //
        // creditsLabel
        //
        creditsLabel.Dock = DockStyle.Fill;
        creditsLabel.Margin = new Padding(0, 0, 8, 0);
        creditsLabel.Name = "creditsLabel";
        creditsLabel.Text = "Credits";
        creditsLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // creditsNumeric
        //
        creditsNumeric.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        creditsNumeric.Margin = new Padding(0, 6, 20, 6);
        creditsNumeric.Maximum = 2147483647M;
        creditsNumeric.Minimum = 0M;
        creditsNumeric.Name = "creditsNumeric";
        creditsNumeric.TabIndex = 3;
        creditsNumeric.ValueChanged += FormField_Changed;
        //
        // colorLabel
        //
        colorLabel.Dock = DockStyle.Fill;
        colorLabel.Margin = new Padding(0, 0, 8, 0);
        colorLabel.Name = "colorLabel";
        colorLabel.Text = "Colour";
        colorLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // colorButton
        //
        colorButton.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        colorButton.BackColor = Color.FromArgb(139, 30, 63);
        colorButton.Cursor = Cursors.Hand;
        colorButton.FlatAppearance.BorderSize = 0;
        colorButton.FlatStyle = FlatStyle.Flat;
        colorButton.ForeColor = Color.White;
        colorButton.Margin = new Padding(0, 4, 20, 4);
        colorButton.Name = "colorButton";
        colorButton.Size = new Size(200, 32);
        colorButton.TabIndex = 4;
        colorButton.Text = "#8B1E3F";
        colorButton.UseVisualStyleBackColor = false;
        colorButton.Click += ColorButton_Click;
        //
        // buttonsPanel
        //
        buttonsPanel.Controls.Add(cancelButton);
        buttonsPanel.Controls.Add(saveButton);
        buttonsPanel.Dock = DockStyle.Fill;
        buttonsPanel.FlowDirection = FlowDirection.RightToLeft;
        buttonsPanel.Margin = new Padding(0, 8, 0, 0);
        buttonsPanel.Name = "buttonsPanel";
        buttonsPanel.TabIndex = 5;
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
        saveButton.Size = new Size(90, 34);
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
        cancelButton.Size = new Size(90, 34);
        cancelButton.TabIndex = 1;
        cancelButton.Text = "Cancel";
        cancelButton.UseVisualStyleBackColor = false;
        //
        // colorDialog
        //
        colorDialog.AnyColor = true;
        colorDialog.FullOpen = true;
        //
        // errorProvider
        //
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        errorProvider.SetIconPadding(nameTextBox, 3);
        errorProvider.SetIconPadding(creditsNumeric, 3);
        errorProvider.SetIconPadding(colorButton, 3);
        //
        // CourseEditForm
        //
        AcceptButton = saveButton;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 245, 247);
        CancelButton = cancelButton;
        ClientSize = new Size(500, 360);
        Controls.Add(mainLayout);
        Font = new Font("Segoe UI Variable Text", 10F, FontStyle.Regular, GraphicsUnit.Point);
        ForeColor = Color.FromArgb(31, 41, 55);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "CourseEditForm";
        Padding = new Padding(24);
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Add Course";
        mainLayout.ResumeLayout(false);
        mainLayout.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)creditsNumeric).EndInit();
        buttonsPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel mainLayout;
    private Label nameLabel;
    private Label codeLabel;
    private Label instructorLabel;
    private Label creditsLabel;
    private Label colorLabel;
    private TextBox nameTextBox;
    private TextBox codeTextBox;
    private TextBox instructorTextBox;
    private NumericUpDown creditsNumeric;
    private Button colorButton;
    private FlowLayoutPanel buttonsPanel;
    private Button saveButton;
    private Button cancelButton;
    private ColorDialog colorDialog;
    private ErrorProvider errorProvider;
}
