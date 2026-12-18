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
    /// The rounded card and its coloured top strip are drawn in OnPaintBackground.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        cardLayout = new TableLayoutPanel();
        codePill = new PillLabel();
        creditsLabel = new Label();
        courseNameLabel = new Label();
        instructorLabel = new Label();
        assignmentCountLabel = new Label();
        progressLine = new ProgressLine();
        averageLabel = new Label();
        cardToolTip = new ToolTip(components);
        cardLayout.SuspendLayout();
        SuspendLayout();
        //
        // cardLayout: code and credits, name, instructor, then progress and grade average.
        //
        cardLayout.BackColor = Color.White;
        cardLayout.ColumnCount = 2;
        cardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        cardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96F));
        cardLayout.Controls.Add(codePill, 0, 0);
        cardLayout.Controls.Add(creditsLabel, 1, 0);
        cardLayout.Controls.Add(courseNameLabel, 0, 1);
        cardLayout.Controls.Add(instructorLabel, 0, 2);
        cardLayout.Controls.Add(assignmentCountLabel, 0, 4);
        cardLayout.Controls.Add(progressLine, 0, 5);
        cardLayout.Controls.Add(averageLabel, 0, 6);
        cardLayout.SetColumnSpan(courseNameLabel, 2);
        cardLayout.SetColumnSpan(instructorLabel, 2);
        cardLayout.SetColumnSpan(assignmentCountLabel, 2);
        cardLayout.SetColumnSpan(progressLine, 2);
        cardLayout.SetColumnSpan(averageLabel, 2);
        cardLayout.Dock = DockStyle.Fill;
        cardLayout.Margin = new Padding(0);
        cardLayout.Name = "cardLayout";
        cardLayout.RowCount = 7;
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 14F));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        cardLayout.TabIndex = 0;
        cardLayout.Click += CardPart_Click;
        cardLayout.DoubleClick += CardPart_DoubleClick;
        //
        // codePill: the course code in a badge tinted with the course colour.
        //
        codePill.Anchor = AnchorStyles.Left;
        codePill.Margin = new Padding(0);
        codePill.Name = "codePill";
        codePill.Size = new Size(110, 26);
        codePill.TabIndex = 0;
        codePill.Text = "CODE";
        codePill.Click += CardPart_Click;
        codePill.DoubleClick += CardPart_DoubleClick;
        //
        // creditsLabel
        //
        creditsLabel.Dock = DockStyle.Fill;
        creditsLabel.ForeColor = Color.FromArgb(90, 90, 100);
        creditsLabel.Margin = new Padding(0);
        creditsLabel.Name = "creditsLabel";
        creditsLabel.Text = "0 credits";
        creditsLabel.TextAlign = ContentAlignment.MiddleRight;
        creditsLabel.UseMnemonic = false;
        creditsLabel.Click += CardPart_Click;
        creditsLabel.DoubleClick += CardPart_DoubleClick;
        //
        // courseNameLabel
        //
        courseNameLabel.AutoEllipsis = false;
        courseNameLabel.AutoSize = false;
        courseNameLabel.Dock = DockStyle.Fill;
        courseNameLabel.Font = new Font("Bahnschrift SemiBold", 14F, FontStyle.Regular, GraphicsUnit.Point);
        courseNameLabel.ForeColor = Color.FromArgb(31, 41, 55);
        courseNameLabel.Margin = new Padding(0);
        courseNameLabel.Name = "courseNameLabel";
        courseNameLabel.Text = "Course name";
        courseNameLabel.TextAlign = ContentAlignment.BottomLeft;
        courseNameLabel.UseMnemonic = false;
        courseNameLabel.Click += CardPart_Click;
        courseNameLabel.DoubleClick += CardPart_DoubleClick;
        courseNameLabel.SizeChanged += FittedLabel_SizeChanged;
        //
        // instructorLabel
        //
        instructorLabel.AutoEllipsis = false;
        instructorLabel.Dock = DockStyle.Fill;
        instructorLabel.ForeColor = Color.FromArgb(90, 90, 100);
        instructorLabel.Margin = new Padding(0);
        instructorLabel.Name = "instructorLabel";
        instructorLabel.Text = "Instructor";
        instructorLabel.TextAlign = ContentAlignment.MiddleLeft;
        instructorLabel.UseMnemonic = false;
        instructorLabel.Click += CardPart_Click;
        instructorLabel.DoubleClick += CardPart_DoubleClick;
        instructorLabel.SizeChanged += FittedLabel_SizeChanged;
        //
        // assignmentCountLabel
        //
        assignmentCountLabel.Dock = DockStyle.Fill;
        assignmentCountLabel.Font = new Font("Segoe UI Variable Text", 9F, FontStyle.Regular, GraphicsUnit.Point);
        assignmentCountLabel.ForeColor = Color.FromArgb(90, 90, 100);
        assignmentCountLabel.Margin = new Padding(0);
        assignmentCountLabel.Name = "assignmentCountLabel";
        assignmentCountLabel.Text = "No assignments yet";
        assignmentCountLabel.TextAlign = ContentAlignment.BottomLeft;
        assignmentCountLabel.Click += CardPart_Click;
        assignmentCountLabel.DoubleClick += CardPart_DoubleClick;
        //
        // progressLine: the share of this course's assignments that are done.
        //
        progressLine.Dock = DockStyle.Fill;
        progressLine.Margin = new Padding(0, 3, 0, 3);
        progressLine.Name = "progressLine";
        progressLine.TabIndex = 1;
        progressLine.Click += CardPart_Click;
        progressLine.DoubleClick += CardPart_DoubleClick;
        //
        // averageLabel
        //
        averageLabel.Dock = DockStyle.Fill;
        averageLabel.Font = new Font("Bahnschrift SemiBold", 10F, FontStyle.Regular, GraphicsUnit.Point);
        averageLabel.ForeColor = Color.FromArgb(15, 118, 110);
        averageLabel.Margin = new Padding(0);
        averageLabel.Name = "averageLabel";
        averageLabel.Text = "No grades yet";
        averageLabel.TextAlign = ContentAlignment.BottomLeft;
        averageLabel.Click += CardPart_Click;
        averageLabel.DoubleClick += CardPart_DoubleClick;
        //
        // CourseCardControl
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        Controls.Add(cardLayout);
        Cursor = Cursors.Hand;
        Font = new Font("Segoe UI Variable Text", 10F, FontStyle.Regular, GraphicsUnit.Point);
        Margin = new Padding(0, 0, 16, 16);
        MinimumSize = new Size(300, 220);
        Name = "CourseCardControl";
        Padding = new Padding(20, 18, 20, 14);
        Size = new Size(400, 220);
        cardLayout.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel cardLayout;
    private PillLabel codePill;
    private Label creditsLabel;
    private Label courseNameLabel;
    private Label instructorLabel;
    private Label assignmentCountLabel;
    private ProgressLine progressLine;
    private Label averageLabel;
    private ToolTip cardToolTip;
}
