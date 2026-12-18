namespace StudyTrack.Forms;

partial class CoursesControl
{
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Release the resources used by this control.
    /// </summary>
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
        components = new System.ComponentModel.Container();
        mainLayout = new TableLayoutPanel();
        titleLabel = new Label();
        toolbarPanel = new FlowLayoutPanel();
        addButton = new Button();
        editButton = new Button();
        deleteButton = new Button();
        hintLabel = new Label();
        coursesFlowPanel = new FlowLayoutPanel();
        mainLayout.SuspendLayout();
        toolbarPanel.SuspendLayout();
        SuspendLayout();
        //
        // mainLayout: title with the buttons beside it, a short hint, then the cards.
        //
        mainLayout.ColumnCount = 2;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 320F));
        mainLayout.Controls.Add(titleLabel, 0, 0);
        mainLayout.Controls.Add(toolbarPanel, 1, 0);
        mainLayout.Controls.Add(hintLabel, 0, 1);
        mainLayout.Controls.Add(coursesFlowPanel, 0, 2);
        mainLayout.SetColumnSpan(hintLabel, 2);
        mainLayout.SetColumnSpan(coursesFlowPanel, 2);
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.Margin = new Padding(0);
        mainLayout.Name = "mainLayout";
        mainLayout.RowCount = 3;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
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
        titleLabel.Text = "Courses";
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // toolbarPanel: Edit, Delete and Add, right-aligned beside the title.
        //
        toolbarPanel.Controls.Add(addButton);
        toolbarPanel.Controls.Add(deleteButton);
        toolbarPanel.Controls.Add(editButton);
        toolbarPanel.Dock = DockStyle.Fill;
        toolbarPanel.FlowDirection = FlowDirection.RightToLeft;
        toolbarPanel.Margin = new Padding(0);
        toolbarPanel.Name = "toolbarPanel";
        toolbarPanel.Padding = new Padding(0, 13, 0, 0);
        toolbarPanel.TabIndex = 1;
        toolbarPanel.WrapContents = false;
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
        addButton.Margin = new Padding(0);
        addButton.Name = "addButton";
        addButton.Size = new Size(124, 38);
        addButton.TabIndex = 0;
        addButton.Text = "Add course";
        addButton.UseVisualStyleBackColor = false;
        addButton.Click += AddButton_Click;
        //
        // editButton
        //
        editButton.BackColor = Color.White;
        editButton.Cursor = Cursors.Hand;
        editButton.FlatAppearance.BorderSize = 0;
        editButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 220, 227);
        editButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(231, 231, 235);
        editButton.FlatStyle = FlatStyle.Flat;
        editButton.ForeColor = Color.FromArgb(54, 54, 63);
        editButton.Margin = new Padding(0, 0, 8, 0);
        editButton.Name = "editButton";
        editButton.Size = new Size(80, 38);
        editButton.TabIndex = 1;
        editButton.Text = "Edit";
        editButton.UseVisualStyleBackColor = false;
        editButton.Click += EditButton_Click;
        //
        // deleteButton
        //
        deleteButton.BackColor = Color.White;
        deleteButton.Cursor = Cursors.Hand;
        deleteButton.FlatAppearance.BorderSize = 0;
        deleteButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(220, 220, 227);
        deleteButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(231, 231, 235);
        deleteButton.FlatStyle = FlatStyle.Flat;
        deleteButton.ForeColor = Color.FromArgb(54, 54, 63);
        deleteButton.Margin = new Padding(0, 0, 8, 0);
        deleteButton.Name = "deleteButton";
        deleteButton.Size = new Size(80, 38);
        deleteButton.TabIndex = 2;
        deleteButton.Text = "Delete";
        deleteButton.UseVisualStyleBackColor = false;
        deleteButton.Click += DeleteButton_Click;
        //
        // hintLabel
        //
        hintLabel.Dock = DockStyle.Fill;
        hintLabel.ForeColor = Color.FromArgb(90, 90, 100);
        hintLabel.Margin = new Padding(0);
        hintLabel.Name = "hintLabel";
        hintLabel.TabIndex = 2;
        hintLabel.Text = "Click a course to select it. Double-click to edit it.";
        hintLabel.TextAlign = ContentAlignment.TopLeft;
        //
        // coursesFlowPanel
        //
        coursesFlowPanel.AutoScroll = true;
        coursesFlowPanel.BackColor = Color.FromArgb(245, 245, 247);
        coursesFlowPanel.Dock = DockStyle.Fill;
        coursesFlowPanel.FlowDirection = FlowDirection.LeftToRight;
        coursesFlowPanel.Margin = new Padding(0);
        coursesFlowPanel.Name = "coursesFlowPanel";
        coursesFlowPanel.TabIndex = 3;
        coursesFlowPanel.WrapContents = true;
        coursesFlowPanel.Resize += CoursesFlowPanel_Resize;
        //
        // CoursesControl
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 245, 247);
        Controls.Add(mainLayout);
        Font = new Font("Segoe UI Variable Text", 10F, FontStyle.Regular, GraphicsUnit.Point);
        Name = "CoursesControl";
        Padding = new Padding(32);
        Size = new Size(900, 650);
        Load += CoursesControl_Load;
        VisibleChanged += CoursesControl_VisibleChanged;
        toolbarPanel.ResumeLayout(false);
        toolbarPanel.PerformLayout();
        mainLayout.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel mainLayout;
    private Label titleLabel;
    private FlowLayoutPanel toolbarPanel;
    private Button addButton;
    private Button editButton;
    private Button deleteButton;
    private Label hintLabel;
    private FlowLayoutPanel coursesFlowPanel;
}
