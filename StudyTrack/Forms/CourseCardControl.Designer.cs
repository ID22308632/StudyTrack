namespace StudyTrack.Forms;

partial class CourseCardControl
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
    /// Required method for Designer support. Edit the card layout with the Designer.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        colorBarPanel = new Panel();
        cardLayout = new TableLayoutPanel();
        courseNameLabel = new Label();
        codeLabel = new Label();
        instructorLabel = new Label();
        creditsLabel = new Label();
        assignmentCountLabel = new Label();
        completedCountLabel = new Label();
        averageLabel = new Label();
        cardToolTip = new ToolTip(components);
        cardLayout.SuspendLayout();
        SuspendLayout();
        //
        // colorBarPanel
        //
        colorBarPanel.BackColor = Color.FromArgb(139, 30, 63);
        colorBarPanel.Dock = DockStyle.Left;
        colorBarPanel.Name = "colorBarPanel";
        colorBarPanel.Size = new Size(6, 246);
        colorBarPanel.TabIndex = 0;
        colorBarPanel.Click += CardPart_Click;
        colorBarPanel.DoubleClick += CardPart_DoubleClick;
        //
        // cardLayout
        //
        cardLayout.ColumnCount = 1;
        cardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        cardLayout.Controls.Add(courseNameLabel, 0, 0);
        cardLayout.Controls.Add(codeLabel, 0, 1);
        cardLayout.Controls.Add(instructorLabel, 0, 2);
        cardLayout.Controls.Add(creditsLabel, 0, 3);
        cardLayout.Controls.Add(assignmentCountLabel, 0, 4);
        cardLayout.Controls.Add(completedCountLabel, 0, 5);
        cardLayout.Controls.Add(averageLabel, 0, 6);
        cardLayout.Dock = DockStyle.Fill;
        cardLayout.Margin = new Padding(0);
        cardLayout.Name = "cardLayout";
        cardLayout.Padding = new Padding(14, 12, 12, 12);
        cardLayout.RowCount = 7;
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        cardLayout.TabIndex = 1;
        cardLayout.Click += CardPart_Click;
        cardLayout.DoubleClick += CardPart_DoubleClick;
        //
        // courseNameLabel
        //
        courseNameLabel.AutoEllipsis = true;
        courseNameLabel.Dock = DockStyle.Fill;
        courseNameLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
        courseNameLabel.ForeColor = Color.FromArgb(31, 41, 55);
        courseNameLabel.Margin = new Padding(0);
        courseNameLabel.Name = "courseNameLabel";
        courseNameLabel.Text = "Course name";
        courseNameLabel.TextAlign = ContentAlignment.MiddleLeft;
        courseNameLabel.Click += CardPart_Click;
        courseNameLabel.DoubleClick += CardPart_DoubleClick;
        //
        // codeLabel
        //
        codeLabel.AutoEllipsis = true;
        codeLabel.Dock = DockStyle.Fill;
        codeLabel.ForeColor = Color.FromArgb(95, 95, 105);
        codeLabel.Margin = new Padding(0);
        codeLabel.Name = "codeLabel";
        codeLabel.Text = "Code:";
        codeLabel.TextAlign = ContentAlignment.MiddleLeft;
        codeLabel.Click += CardPart_Click;
        codeLabel.DoubleClick += CardPart_DoubleClick;
        //
        // instructorLabel
        //
        instructorLabel.AutoEllipsis = true;
        instructorLabel.Dock = DockStyle.Fill;
        instructorLabel.ForeColor = Color.FromArgb(95, 95, 105);
        instructorLabel.Margin = new Padding(0);
        instructorLabel.Name = "instructorLabel";
        instructorLabel.Text = "Instructor:";
        instructorLabel.TextAlign = ContentAlignment.MiddleLeft;
        instructorLabel.Click += CardPart_Click;
        instructorLabel.DoubleClick += CardPart_DoubleClick;
        //
        // creditsLabel
        //
        creditsLabel.Dock = DockStyle.Fill;
        creditsLabel.ForeColor = Color.FromArgb(54, 54, 63);
        creditsLabel.Margin = new Padding(0);
        creditsLabel.Name = "creditsLabel";
        creditsLabel.Text = "Credits: 0";
        creditsLabel.TextAlign = ContentAlignment.MiddleLeft;
        creditsLabel.Click += CardPart_Click;
        creditsLabel.DoubleClick += CardPart_DoubleClick;
        //
        // assignmentCountLabel
        //
        assignmentCountLabel.Dock = DockStyle.Fill;
        assignmentCountLabel.ForeColor = Color.FromArgb(54, 54, 63);
        assignmentCountLabel.Margin = new Padding(0);
        assignmentCountLabel.Name = "assignmentCountLabel";
        assignmentCountLabel.Text = "Assignments: 0";
        assignmentCountLabel.TextAlign = ContentAlignment.MiddleLeft;
        assignmentCountLabel.Click += CardPart_Click;
        assignmentCountLabel.DoubleClick += CardPart_DoubleClick;
        //
        // completedCountLabel
        //
        completedCountLabel.Dock = DockStyle.Fill;
        completedCountLabel.ForeColor = Color.FromArgb(54, 54, 63);
        completedCountLabel.Margin = new Padding(0);
        completedCountLabel.Name = "completedCountLabel";
        completedCountLabel.Text = "Completed: 0";
        completedCountLabel.TextAlign = ContentAlignment.MiddleLeft;
        completedCountLabel.Click += CardPart_Click;
        completedCountLabel.DoubleClick += CardPart_DoubleClick;
        //
        // averageLabel
        //
        averageLabel.Dock = DockStyle.Fill;
        averageLabel.ForeColor = Color.FromArgb(139, 30, 63);
        averageLabel.Margin = new Padding(0);
        averageLabel.Name = "averageLabel";
        averageLabel.Text = "No grades yet";
        averageLabel.TextAlign = ContentAlignment.MiddleLeft;
        averageLabel.Click += CardPart_Click;
        averageLabel.DoubleClick += CardPart_DoubleClick;
        //
        // CourseCardControl
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        Controls.Add(cardLayout);
        Controls.Add(colorBarPanel);
        Cursor = Cursors.Hand;
        Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        Margin = new Padding(0, 0, 16, 16);
        Name = "CourseCardControl";
        Padding = new Padding(2);
        Size = new Size(310, 250);
        cardLayout.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Panel colorBarPanel;
    private TableLayoutPanel cardLayout;
    private Label courseNameLabel;
    private Label codeLabel;
    private Label instructorLabel;
    private Label creditsLabel;
    private Label assignmentCountLabel;
    private Label completedCountLabel;
    private Label averageLabel;
    private ToolTip cardToolTip;
}
