namespace StudyTrack.Forms;

partial class GradeEditForm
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
        nameTextBox = new TextBox();
        scoreLabel = new Label();
        scoreTextBox = new TextBox();
        maxScoreLabel = new Label();
        maxScoreTextBox = new TextBox();
        weightLabel = new Label();
        weightTextBox = new TextBox();
        buttonsPanel = new FlowLayoutPanel();
        saveButton = new Button();
        cancelButton = new Button();
        errorProvider = new ErrorProvider(components);
        mainLayout.SuspendLayout();
        buttonsPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        SuspendLayout();
        //
        // mainLayout
        //
        mainLayout.ColumnCount = 2;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 116F));
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainLayout.Controls.Add(nameLabel, 0, 0);
        mainLayout.Controls.Add(nameTextBox, 1, 0);
        mainLayout.Controls.Add(scoreLabel, 0, 1);
        mainLayout.Controls.Add(scoreTextBox, 1, 1);
        mainLayout.Controls.Add(maxScoreLabel, 0, 2);
        mainLayout.Controls.Add(maxScoreTextBox, 1, 2);
        mainLayout.Controls.Add(weightLabel, 0, 3);
        mainLayout.Controls.Add(weightTextBox, 1, 3);
        mainLayout.Controls.Add(buttonsPanel, 0, 4);
        mainLayout.SetColumnSpan(buttonsPanel, 2);
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.Margin = new Padding(0);
        mainLayout.Name = "mainLayout";
        mainLayout.RowCount = 5;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        mainLayout.TabIndex = 0;
        //
        // Name
        //
        nameLabel.Dock = DockStyle.Fill;
        nameLabel.Margin = new Padding(0, 0, 8, 0);
        nameLabel.Name = "nameLabel";
        nameLabel.Text = "Name";
        nameLabel.TextAlign = ContentAlignment.MiddleLeft;
        nameTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        nameTextBox.Margin = new Padding(0, 6, 24, 6);
        nameTextBox.Name = "nameTextBox";
        nameTextBox.TabIndex = 0;
        nameTextBox.TextChanged += FormField_Changed;
        //
        // Score obtained
        //
        scoreLabel.Dock = DockStyle.Fill;
        scoreLabel.Margin = new Padding(0, 0, 8, 0);
        scoreLabel.Name = "scoreLabel";
        scoreLabel.Text = "Score obtained";
        scoreLabel.TextAlign = ContentAlignment.MiddleLeft;
        scoreTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        scoreTextBox.Margin = new Padding(0, 6, 24, 6);
        scoreTextBox.Name = "scoreTextBox";
        scoreTextBox.TabIndex = 1;
        scoreTextBox.TextChanged += FormField_Changed;
        //
        // Max score
        //
        maxScoreLabel.Dock = DockStyle.Fill;
        maxScoreLabel.Margin = new Padding(0, 0, 8, 0);
        maxScoreLabel.Name = "maxScoreLabel";
        maxScoreLabel.Text = "Max score";
        maxScoreLabel.TextAlign = ContentAlignment.MiddleLeft;
        maxScoreTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        maxScoreTextBox.Margin = new Padding(0, 6, 24, 6);
        maxScoreTextBox.Name = "maxScoreTextBox";
        maxScoreTextBox.TabIndex = 2;
        maxScoreTextBox.Text = "100";
        maxScoreTextBox.TextChanged += FormField_Changed;
        //
        // Weight
        //
        weightLabel.Dock = DockStyle.Fill;
        weightLabel.Margin = new Padding(0, 0, 8, 0);
        weightLabel.Name = "weightLabel";
        weightLabel.Text = "Weight %";
        weightLabel.TextAlign = ContentAlignment.MiddleLeft;
        weightTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        weightTextBox.Margin = new Padding(0, 6, 24, 6);
        weightTextBox.Name = "weightTextBox";
        weightTextBox.TabIndex = 3;
        weightTextBox.TextChanged += FormField_Changed;
        //
        // buttonsPanel
        //
        buttonsPanel.Controls.Add(cancelButton);
        buttonsPanel.Controls.Add(saveButton);
        buttonsPanel.Dock = DockStyle.Fill;
        buttonsPanel.FlowDirection = FlowDirection.RightToLeft;
        buttonsPanel.Margin = new Padding(0, 16, 0, 0);
        buttonsPanel.Name = "buttonsPanel";
        buttonsPanel.TabIndex = 4;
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
        // errorProvider
        //
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        errorProvider.SetIconPadding(nameTextBox, 3);
        errorProvider.SetIconPadding(scoreTextBox, 3);
        errorProvider.SetIconPadding(maxScoreTextBox, 3);
        errorProvider.SetIconPadding(weightTextBox, 3);
        //
        // GradeEditForm
        //
        AcceptButton = saveButton;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 245, 247);
        CancelButton = cancelButton;
        ClientSize = new Size(440, 276);
        Controls.Add(mainLayout);
        Font = new Font("Segoe UI Variable Text", 10F, FontStyle.Regular, GraphicsUnit.Point);
        ForeColor = Color.FromArgb(31, 41, 55);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "GradeEditForm";
        Padding = new Padding(24);
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Add Grade";
        mainLayout.ResumeLayout(false);
        mainLayout.PerformLayout();
        buttonsPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel mainLayout;
    private Label nameLabel;
    private TextBox nameTextBox;
    private Label scoreLabel;
    private TextBox scoreTextBox;
    private Label maxScoreLabel;
    private TextBox maxScoreTextBox;
    private Label weightLabel;
    private TextBox weightTextBox;
    private FlowLayoutPanel buttonsPanel;
    private Button saveButton;
    private Button cancelButton;
    private ErrorProvider errorProvider;
}
