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
        courseCodeLabel = new Label();
        cardLayout = new TableLayoutPanel();
        courseNameLabel = new Label();
        codeLabel = new Label();
        instructorLabel = new Label();
        assignmentCountLabel = new Label();
        averageLabel = new Label();
        cardToolTip = new ToolTip(components);
        colorBarPanel.SuspendLayout();
        cardLayout.SuspendLayout();
        SuspendLayout();
        //
        // colorBarPanel
        //
        colorBarPanel.BackColor = Color.FromArgb(15, 118, 110);
        colorBarPanel.Controls.Add(courseCodeLabel);
        colorBarPanel.Dock = DockStyle.Top;
        colorBarPanel.Height = 44;
        colorBarPanel.Name = "colorBarPanel";
        colorBarPanel.TabIndex = 0;
        colorBarPanel.Paint += ColorBarPanel_Paint;
        colorBarPanel.Click += CardPart_Click;
        colorBarPanel.DoubleClick += CardPart_DoubleClick;
        //
        // courseCodeLabel
        //
        courseCodeLabel.AutoEllipsis = false;
        courseCodeLabel.BackColor = Color.FromArgb(32, 36, 45);
        courseCodeLabel.ForeColor = Color.White;
        courseCodeLabel.Font = new Font("Bahnschrift SemiBold", 9F, FontStyle.Regular, GraphicsUnit.Point);
        courseCodeLabel.Location = new Point(12, 9);
        courseCodeLabel.Name = "courseCodeLabel";
        courseCodeLabel.Size = new Size(136, 26);
        courseCodeLabel.Text = "Course code";
        courseCodeLabel.TextAlign = ContentAlignment.MiddleCenter;
        courseCodeLabel.UseMnemonic = false;
        courseCodeLabel.Click += CardPart_Click;
        courseCodeLabel.DoubleClick += CardPart_DoubleClick;
        courseCodeLabel.SizeChanged += FittedLabel_SizeChanged;
        //
        // cardLayout
        //
        cardLayout.ColumnCount = 1;
        cardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        cardLayout.Controls.Add(courseNameLabel, 0, 0);
        cardLayout.Controls.Add(codeLabel, 0, 1);
        cardLayout.Controls.Add(instructorLabel, 0, 2);
        cardLayout.Controls.Add(assignmentCountLabel, 0, 3);
        cardLayout.Controls.Add(averageLabel, 0, 4);
        cardLayout.Dock = DockStyle.Fill;
        cardLayout.Margin = new Padding(0);
        cardLayout.Name = "cardLayout";
        cardLayout.Padding = new Padding(12);
        cardLayout.RowCount = 5;
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 24F));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 19F));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 19F));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 19F));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 19F));
        cardLayout.TabIndex = 1;
        cardLayout.Click += CardPart_Click;
        cardLayout.DoubleClick += CardPart_DoubleClick;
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
        courseNameLabel.TextAlign = ContentAlignment.MiddleLeft;
        courseNameLabel.UseMnemonic = false;
        courseNameLabel.Click += CardPart_Click;
        courseNameLabel.DoubleClick += CardPart_DoubleClick;
        courseNameLabel.SizeChanged += FittedLabel_SizeChanged;
        //
        // codeLabel
        //
        codeLabel.AutoEllipsis = true;
        codeLabel.Dock = DockStyle.Fill;
        codeLabel.ForeColor = Color.FromArgb(54, 54, 63);
        codeLabel.Margin = new Padding(0);
        codeLabel.Name = "codeLabel";
        codeLabel.Text = "Credits: 0";
        codeLabel.TextAlign = ContentAlignment.MiddleLeft;
        codeLabel.UseMnemonic = false;
        codeLabel.Click += CardPart_Click;
        codeLabel.DoubleClick += CardPart_DoubleClick;
        //
        // instructorLabel
        //
        instructorLabel.AutoEllipsis = false;
        instructorLabel.Dock = DockStyle.Fill;
        instructorLabel.ForeColor = Color.FromArgb(54, 54, 63);
        instructorLabel.Margin = new Padding(0);
        instructorLabel.Name = "instructorLabel";
        instructorLabel.Text = "Instructor:";
        instructorLabel.TextAlign = ContentAlignment.MiddleLeft;
        instructorLabel.UseMnemonic = false;
        instructorLabel.Click += CardPart_Click;
        instructorLabel.DoubleClick += CardPart_DoubleClick;
        instructorLabel.SizeChanged += FittedLabel_SizeChanged;
        //
        // assignmentCountLabel
        //
        assignmentCountLabel.Dock = DockStyle.Fill;
        assignmentCountLabel.ForeColor = Color.FromArgb(54, 54, 63);
        assignmentCountLabel.Margin = new Padding(0);
        assignmentCountLabel.Name = "assignmentCountLabel";
        assignmentCountLabel.Text = "Assignments: 0  |  Completed: 0";
        assignmentCountLabel.TextAlign = ContentAlignment.MiddleLeft;
        assignmentCountLabel.Click += CardPart_Click;
        assignmentCountLabel.DoubleClick += CardPart_DoubleClick;
        //
        // averageLabel
        //
        averageLabel.Dock = DockStyle.Fill;
        averageLabel.ForeColor = Color.FromArgb(15, 118, 110);
        averageLabel.Margin = new Padding(0);
        averageLabel.Name = "averageLabel";
        averageLabel.Text = "No grades yet";
        averageLabel.TextAlign = ContentAlignment.MiddleLeft;
        averageLabel.Click += CardPart_Click;
        averageLabel.DoubleClick += CardPart_DoubleClick;
        //
        // CourseCardControl
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        Controls.Add(cardLayout);
        Controls.Add(colorBarPanel);
        Cursor = Cursors.Hand;
        Font = new Font("Segoe UI Variable Text", 10F, FontStyle.Regular, GraphicsUnit.Point);
        Margin = new Padding(10);
        MinimumSize = new Size(320, 230);
        Name = "CourseCardControl";
        Padding = new Padding(2);
        Size = new Size(420, 230);
        colorBarPanel.ResumeLayout(false);
        cardLayout.ResumeLayout(true);
        ResumeLayout(true);
    }

    #endregion

    private Panel colorBarPanel;
    private Label courseCodeLabel;
    private TableLayoutPanel cardLayout;
    private Label courseNameLabel;
    private Label codeLabel;
    private Label instructorLabel;
    private Label assignmentCountLabel;
    private Label averageLabel;
    private ToolTip cardToolTip;
}
