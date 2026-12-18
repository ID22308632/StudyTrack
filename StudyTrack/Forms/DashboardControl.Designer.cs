namespace StudyTrack.Forms;

partial class DashboardControl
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
        mainLayout = new TableLayoutPanel();
        headerLayout = new TableLayoutPanel();
        headerTextPanel = new Panel();
        greetingLabel = new Label();
        dateSummaryLabel = new Label();
        studyCard = new CardPanel();
        studyLabel = new Label();
        studyIcon = new IconBadge();
        nextUpCard = new CardPanel();
        nextUpLayout = new TableLayoutPanel();
        nextUpTextPanel = new Panel();
        nextUpCaptionLabel = new Label();
        nextUpTitleLabel = new Label();
        nextUpCoursePanel = new Panel();
        nextUpCourseDot = new CourseDot();
        nextUpCourseLabel = new Label();
        nextUpProgressPanel = new Panel();
        nextUpProgress = new ProgressLine();
        nextUpSubtasksLabel = new Label();
        nextUpDaysPanel = new Panel();
        daysValueLabel = new Label();
        daysCaptionLabel = new Label();
        openButton = new Button();
        statsLayout = new TableLayoutPanel();
        totalCard = new CardPanel();
        totalValueLabel = new Label();
        totalCaptionLabel = new Label();
        totalIcon = new IconBadge();
        dueCard = new CardPanel();
        dueValueLabel = new Label();
        dueCaptionLabel = new Label();
        dueIcon = new IconBadge();
        overdueCard = new CardPanel();
        overdueValueLabel = new Label();
        overdueCaptionLabel = new Label();
        overdueIcon = new IconBadge();
        completedCard = new CardPanel();
        completedValueLabel = new Label();
        completedCaptionLabel = new Label();
        completedIcon = new IconBadge();
        bottomLayout = new TableLayoutPanel();
        deadlinesCard = new CardPanel();
        deadlineList = new BadgeList();
        deadlinesHeaderPanel = new Panel();
        deadlinesTitleLabel = new Label();
        viewAllLink = new LinkLabel();
        coursesCard = new CardPanel();
        tasksPerCourseChart = new TasksPerCourseChart();
        completionDonutChart = new CompletionDonutChart();
        coursesTitleLabel = new Label();
        mainLayout.SuspendLayout();
        headerLayout.SuspendLayout();
        headerTextPanel.SuspendLayout();
        studyCard.SuspendLayout();
        nextUpCard.SuspendLayout();
        nextUpLayout.SuspendLayout();
        nextUpTextPanel.SuspendLayout();
        nextUpCoursePanel.SuspendLayout();
        nextUpProgressPanel.SuspendLayout();
        nextUpDaysPanel.SuspendLayout();
        statsLayout.SuspendLayout();
        totalCard.SuspendLayout();
        dueCard.SuspendLayout();
        overdueCard.SuspendLayout();
        completedCard.SuspendLayout();
        bottomLayout.SuspendLayout();
        deadlinesCard.SuspendLayout();
        deadlinesHeaderPanel.SuspendLayout();
        coursesCard.SuspendLayout();
        SuspendLayout();
        //
        // mainLayout
        //
        mainLayout.ColumnCount = 1;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        mainLayout.Controls.Add(headerLayout, 0, 0);
        mainLayout.Controls.Add(nextUpCard, 0, 1);
        mainLayout.Controls.Add(statsLayout, 0, 2);
        mainLayout.Controls.Add(bottomLayout, 0, 3);
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.Margin = new Padding(0);
        mainLayout.Name = "mainLayout";
        mainLayout.RowCount = 4;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 130F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 86F));
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        mainLayout.TabIndex = 0;
        //
        // headerLayout
        //
        headerLayout.ColumnCount = 2;
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 262F));
        headerLayout.Controls.Add(headerTextPanel, 0, 0);
        headerLayout.Controls.Add(studyCard, 1, 0);
        headerLayout.Dock = DockStyle.Fill;
        headerLayout.Margin = new Padding(0, 0, 0, 12);
        headerLayout.Name = "headerLayout";
        headerLayout.RowCount = 1;
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        headerLayout.TabIndex = 0;
        //
        // headerTextPanel
        //
        headerTextPanel.Controls.Add(dateSummaryLabel);
        headerTextPanel.Controls.Add(greetingLabel);
        headerTextPanel.Dock = DockStyle.Fill;
        headerTextPanel.Margin = new Padding(0);
        headerTextPanel.Name = "headerTextPanel";
        headerTextPanel.TabIndex = 0;
        //
        // greetingLabel
        //
        greetingLabel.AutoEllipsis = true;
        greetingLabel.Dock = DockStyle.Top;
        greetingLabel.Font = new Font("Bahnschrift SemiBold", 22F, FontStyle.Regular, GraphicsUnit.Point);
        greetingLabel.ForeColor = Color.FromArgb(15, 118, 110);
        greetingLabel.Name = "greetingLabel";
        greetingLabel.Size = new Size(600, 38);
        greetingLabel.TabIndex = 0;
        greetingLabel.Text = "Good evening";
        greetingLabel.TextAlign = ContentAlignment.BottomLeft;
        greetingLabel.UseMnemonic = false;
        //
        // dateSummaryLabel
        //
        dateSummaryLabel.AutoEllipsis = true;
        dateSummaryLabel.Dock = DockStyle.Top;
        dateSummaryLabel.ForeColor = Color.FromArgb(90, 90, 100);
        dateSummaryLabel.Name = "dateSummaryLabel";
        dateSummaryLabel.Padding = new Padding(2, 0, 0, 0);
        dateSummaryLabel.Size = new Size(600, 22);
        dateSummaryLabel.TabIndex = 1;
        dateSummaryLabel.Text = "Friday 18 December · 2 deadlines this week";
        dateSummaryLabel.TextAlign = ContentAlignment.MiddleLeft;
        dateSummaryLabel.UseMnemonic = false;
        //
        // studyCard
        //
        studyCard.Dock = DockStyle.Fill;
        studyCard.BackColor = Color.White;
        studyCard.Controls.Add(studyLabel);
        studyCard.Controls.Add(studyIcon);
        studyCard.Margin = new Padding(12, 8, 0, 8);
        studyCard.Name = "studyCard";
        studyCard.Padding = new Padding(8, 4, 12, 4);
        studyCard.Size = new Size(250, 44);
        studyCard.TabIndex = 1;
        //
        // studyIcon
        //
        studyIcon.Dock = DockStyle.Left;
        studyIcon.Glyph = "\uE916";
        studyIcon.Name = "studyIcon";
        studyIcon.ShowCircle = false;
        studyIcon.Size = new Size(30, 34);
        studyIcon.TabIndex = 0;
        studyIcon.Tone = StudyTrack.Helpers.Tone.Warning;
        //
        // studyLabel
        //
        studyLabel.AutoEllipsis = true;
        studyLabel.Dock = DockStyle.Fill;
        studyLabel.ForeColor = Color.FromArgb(90, 90, 100);
        studyLabel.Name = "studyLabel";
        studyLabel.Padding = new Padding(4, 0, 0, 0);
        studyLabel.TabIndex = 1;
        studyLabel.Text = "No study yet today";
        studyLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // nextUpCard
        //
        nextUpCard.AccentSide = CardAccentSide.Left;
        nextUpCard.BackColor = Color.White;
        nextUpCard.Controls.Add(nextUpLayout);
        nextUpCard.Dock = DockStyle.Fill;
        nextUpCard.Margin = new Padding(0, 0, 0, 12);
        nextUpCard.Name = "nextUpCard";
        nextUpCard.Padding = new Padding(22, 10, 16, 10);
        nextUpCard.TabIndex = 1;
        //
        // nextUpLayout
        //
        nextUpLayout.ColumnCount = 2;
        nextUpLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        nextUpLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
        nextUpLayout.Controls.Add(nextUpTextPanel, 0, 0);
        nextUpLayout.Controls.Add(nextUpDaysPanel, 1, 0);
        nextUpLayout.Dock = DockStyle.Fill;
        nextUpLayout.Margin = new Padding(0);
        nextUpLayout.Name = "nextUpLayout";
        nextUpLayout.RowCount = 1;
        nextUpLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        nextUpLayout.TabIndex = 0;
        //
        // nextUpTextPanel
        //
        nextUpTextPanel.Controls.Add(nextUpProgressPanel);
        nextUpTextPanel.Controls.Add(nextUpCoursePanel);
        nextUpTextPanel.Controls.Add(nextUpTitleLabel);
        nextUpTextPanel.Controls.Add(nextUpCaptionLabel);
        nextUpTextPanel.Dock = DockStyle.Fill;
        nextUpTextPanel.Margin = new Padding(0);
        nextUpTextPanel.Name = "nextUpTextPanel";
        nextUpTextPanel.TabIndex = 0;
        //
        // nextUpCaptionLabel
        //
        nextUpCaptionLabel.Dock = DockStyle.Top;
        nextUpCaptionLabel.Font = new Font("Bahnschrift SemiBold", 9F, FontStyle.Regular, GraphicsUnit.Point);
        nextUpCaptionLabel.ForeColor = Color.FromArgb(15, 118, 110);
        nextUpCaptionLabel.Name = "nextUpCaptionLabel";
        nextUpCaptionLabel.Size = new Size(600, 20);
        nextUpCaptionLabel.TabIndex = 0;
        nextUpCaptionLabel.Text = "NEXT UP";
        nextUpCaptionLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // nextUpTitleLabel
        //
        nextUpTitleLabel.AutoEllipsis = true;
        nextUpTitleLabel.Dock = DockStyle.Top;
        nextUpTitleLabel.Font = new Font("Bahnschrift SemiBold", 15F, FontStyle.Regular, GraphicsUnit.Point);
        nextUpTitleLabel.ForeColor = Color.FromArgb(31, 41, 55);
        nextUpTitleLabel.Name = "nextUpTitleLabel";
        nextUpTitleLabel.Size = new Size(600, 30);
        nextUpTitleLabel.TabIndex = 1;
        nextUpTitleLabel.Text = "Assignment title";
        nextUpTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        nextUpTitleLabel.UseMnemonic = false;
        //
        // nextUpCoursePanel
        //
        nextUpCoursePanel.Controls.Add(nextUpCourseLabel);
        nextUpCoursePanel.Controls.Add(nextUpCourseDot);
        nextUpCoursePanel.Dock = DockStyle.Top;
        nextUpCoursePanel.Name = "nextUpCoursePanel";
        nextUpCoursePanel.Size = new Size(600, 24);
        nextUpCoursePanel.TabIndex = 2;
        //
        // nextUpCourseDot
        //
        nextUpCourseDot.Dock = DockStyle.Left;
        nextUpCourseDot.Name = "nextUpCourseDot";
        nextUpCourseDot.Size = new Size(16, 24);
        nextUpCourseDot.TabIndex = 0;
        //
        // nextUpCourseLabel
        //
        nextUpCourseLabel.AutoEllipsis = true;
        nextUpCourseLabel.Dock = DockStyle.Fill;
        nextUpCourseLabel.ForeColor = Color.FromArgb(90, 90, 100);
        nextUpCourseLabel.Name = "nextUpCourseLabel";
        nextUpCourseLabel.Padding = new Padding(4, 0, 0, 0);
        nextUpCourseLabel.TabIndex = 1;
        nextUpCourseLabel.Text = "Course · Category";
        nextUpCourseLabel.TextAlign = ContentAlignment.MiddleLeft;
        nextUpCourseLabel.UseMnemonic = false;
        //
        // nextUpProgressPanel
        //
        nextUpProgressPanel.Controls.Add(nextUpProgress);
        nextUpProgressPanel.Controls.Add(nextUpSubtasksLabel);
        nextUpProgressPanel.Dock = DockStyle.Top;
        nextUpProgressPanel.Name = "nextUpProgressPanel";
        nextUpProgressPanel.Padding = new Padding(0, 4, 0, 0);
        nextUpProgressPanel.Size = new Size(600, 28);
        nextUpProgressPanel.TabIndex = 3;
        //
        // nextUpProgress
        //
        nextUpProgress.Dock = DockStyle.Fill;
        nextUpProgress.Name = "nextUpProgress";
        nextUpProgress.TabIndex = 0;
        //
        // nextUpSubtasksLabel
        //
        nextUpSubtasksLabel.Dock = DockStyle.Right;
        nextUpSubtasksLabel.ForeColor = Color.FromArgb(90, 90, 100);
        nextUpSubtasksLabel.Name = "nextUpSubtasksLabel";
        nextUpSubtasksLabel.Padding = new Padding(12, 0, 0, 0);
        nextUpSubtasksLabel.Size = new Size(190, 24);
        nextUpSubtasksLabel.TabIndex = 1;
        nextUpSubtasksLabel.Text = "No subtasks";
        nextUpSubtasksLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // nextUpDaysPanel
        //
        nextUpDaysPanel.Controls.Add(daysCaptionLabel);
        nextUpDaysPanel.Controls.Add(daysValueLabel);
        nextUpDaysPanel.Controls.Add(openButton);
        nextUpDaysPanel.Dock = DockStyle.Fill;
        nextUpDaysPanel.Margin = new Padding(12, 0, 0, 0);
        nextUpDaysPanel.Name = "nextUpDaysPanel";
        nextUpDaysPanel.TabIndex = 1;
        //
        // daysValueLabel
        //
        daysValueLabel.Dock = DockStyle.Top;
        daysValueLabel.Font = new Font("Bahnschrift SemiBold", 22F, FontStyle.Regular, GraphicsUnit.Point);
        daysValueLabel.ForeColor = Color.FromArgb(146, 64, 14);
        daysValueLabel.Name = "daysValueLabel";
        daysValueLabel.Size = new Size(138, 40);
        daysValueLabel.TabIndex = 0;
        daysValueLabel.Text = "3";
        daysValueLabel.TextAlign = ContentAlignment.BottomCenter;
        //
        // daysCaptionLabel
        //
        daysCaptionLabel.Dock = DockStyle.Top;
        daysCaptionLabel.ForeColor = Color.FromArgb(90, 90, 100);
        daysCaptionLabel.Name = "daysCaptionLabel";
        daysCaptionLabel.Size = new Size(138, 22);
        daysCaptionLabel.TabIndex = 1;
        daysCaptionLabel.Text = "days left";
        daysCaptionLabel.TextAlign = ContentAlignment.TopCenter;
        //
        // openButton
        //
        openButton.BackColor = Color.FromArgb(15, 118, 110);
        openButton.Cursor = Cursors.Hand;
        openButton.Dock = DockStyle.Bottom;
        openButton.FlatAppearance.BorderSize = 0;
        openButton.FlatStyle = FlatStyle.Flat;
        openButton.ForeColor = Color.White;
        openButton.Name = "openButton";
        openButton.Size = new Size(138, 32);
        openButton.TabIndex = 2;
        openButton.Text = "Open";
        openButton.UseVisualStyleBackColor = false;
        openButton.Click += OpenButton_Click;
        //
        // statsLayout
        //
        statsLayout.ColumnCount = 4;
        statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        statsLayout.Controls.Add(totalCard, 0, 0);
        statsLayout.Controls.Add(dueCard, 1, 0);
        statsLayout.Controls.Add(overdueCard, 2, 0);
        statsLayout.Controls.Add(completedCard, 3, 0);
        statsLayout.Dock = DockStyle.Fill;
        statsLayout.Margin = new Padding(0);
        statsLayout.Name = "statsLayout";
        statsLayout.RowCount = 1;
        statsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        statsLayout.TabIndex = 2;
        //
        // totalCard
        //
        totalCard.BackColor = Color.White;
        totalCard.Controls.Add(totalValueLabel);
        totalCard.Controls.Add(totalCaptionLabel);
        totalCard.Controls.Add(totalIcon);
        totalCard.Dock = DockStyle.Fill;
        totalCard.Margin = new Padding(0, 0, 12, 12);
        totalCard.Name = "totalCard";
        totalCard.Padding = new Padding(14, 10, 8, 10);
        totalCard.TabIndex = 0;
        //
        // totalIcon
        //
        totalIcon.Dock = DockStyle.Left;
        totalIcon.Glyph = "\uE9D5";
        totalIcon.Name = "totalIcon";
        totalIcon.Size = new Size(40, 54);
        totalIcon.TabIndex = 0;
        totalIcon.Tone = StudyTrack.Helpers.Tone.Accent;
        //
        // totalValueLabel
        //
        totalValueLabel.Dock = DockStyle.Fill;
        totalValueLabel.Font = new Font("Bahnschrift SemiBold", 18F, FontStyle.Regular, GraphicsUnit.Point);
        totalValueLabel.ForeColor = Color.FromArgb(31, 41, 55);
        totalValueLabel.Name = "totalValueLabel";
        totalValueLabel.Padding = new Padding(10, 0, 0, 0);
        totalValueLabel.TabIndex = 1;
        totalValueLabel.Text = "—";
        totalValueLabel.TextAlign = ContentAlignment.BottomLeft;
        //
        // totalCaptionLabel
        //
        totalCaptionLabel.AutoEllipsis = true;
        totalCaptionLabel.Dock = DockStyle.Bottom;
        totalCaptionLabel.ForeColor = Color.FromArgb(90, 90, 100);
        totalCaptionLabel.Name = "totalCaptionLabel";
        totalCaptionLabel.Padding = new Padding(10, 0, 0, 0);
        totalCaptionLabel.Size = new Size(150, 22);
        totalCaptionLabel.TabIndex = 2;
        totalCaptionLabel.Text = "Total tasks";
        //
        // dueCard
        //
        dueCard.BackColor = Color.White;
        dueCard.Controls.Add(dueValueLabel);
        dueCard.Controls.Add(dueCaptionLabel);
        dueCard.Controls.Add(dueIcon);
        dueCard.Dock = DockStyle.Fill;
        dueCard.Margin = new Padding(0, 0, 12, 12);
        dueCard.Name = "dueCard";
        dueCard.Padding = new Padding(14, 10, 8, 10);
        dueCard.TabIndex = 1;
        //
        // dueIcon
        //
        dueIcon.Dock = DockStyle.Left;
        dueIcon.Glyph = "\uE787";
        dueIcon.Name = "dueIcon";
        dueIcon.Size = new Size(40, 54);
        dueIcon.TabIndex = 0;
        dueIcon.Tone = StudyTrack.Helpers.Tone.Warning;
        //
        // dueValueLabel
        //
        dueValueLabel.Dock = DockStyle.Fill;
        dueValueLabel.Font = new Font("Bahnschrift SemiBold", 18F, FontStyle.Regular, GraphicsUnit.Point);
        dueValueLabel.ForeColor = Color.FromArgb(31, 41, 55);
        dueValueLabel.Name = "dueValueLabel";
        dueValueLabel.Padding = new Padding(10, 0, 0, 0);
        dueValueLabel.TabIndex = 1;
        dueValueLabel.Text = "—";
        dueValueLabel.TextAlign = ContentAlignment.BottomLeft;
        //
        // dueCaptionLabel
        //
        dueCaptionLabel.AutoEllipsis = true;
        dueCaptionLabel.Dock = DockStyle.Bottom;
        dueCaptionLabel.ForeColor = Color.FromArgb(90, 90, 100);
        dueCaptionLabel.Name = "dueCaptionLabel";
        dueCaptionLabel.Padding = new Padding(10, 0, 0, 0);
        dueCaptionLabel.Size = new Size(150, 22);
        dueCaptionLabel.TabIndex = 2;
        dueCaptionLabel.Text = "Due this week";
        //
        // overdueCard
        //
        overdueCard.BackColor = Color.White;
        overdueCard.Controls.Add(overdueValueLabel);
        overdueCard.Controls.Add(overdueCaptionLabel);
        overdueCard.Controls.Add(overdueIcon);
        overdueCard.Dock = DockStyle.Fill;
        overdueCard.Margin = new Padding(0, 0, 12, 12);
        overdueCard.Name = "overdueCard";
        overdueCard.Padding = new Padding(14, 10, 8, 10);
        overdueCard.TabIndex = 2;
        //
        // overdueIcon
        //
        overdueIcon.Dock = DockStyle.Left;
        overdueIcon.Glyph = "\uE7BA";
        overdueIcon.Name = "overdueIcon";
        overdueIcon.Size = new Size(40, 54);
        overdueIcon.TabIndex = 0;
        overdueIcon.Tone = StudyTrack.Helpers.Tone.Danger;
        //
        // overdueValueLabel
        //
        overdueValueLabel.Dock = DockStyle.Fill;
        overdueValueLabel.Font = new Font("Bahnschrift SemiBold", 18F, FontStyle.Regular, GraphicsUnit.Point);
        overdueValueLabel.ForeColor = Color.FromArgb(185, 28, 28);
        overdueValueLabel.Name = "overdueValueLabel";
        overdueValueLabel.Padding = new Padding(10, 0, 0, 0);
        overdueValueLabel.TabIndex = 1;
        overdueValueLabel.Text = "—";
        overdueValueLabel.TextAlign = ContentAlignment.BottomLeft;
        //
        // overdueCaptionLabel
        //
        overdueCaptionLabel.AutoEllipsis = true;
        overdueCaptionLabel.Dock = DockStyle.Bottom;
        overdueCaptionLabel.ForeColor = Color.FromArgb(90, 90, 100);
        overdueCaptionLabel.Name = "overdueCaptionLabel";
        overdueCaptionLabel.Padding = new Padding(10, 0, 0, 0);
        overdueCaptionLabel.Size = new Size(150, 22);
        overdueCaptionLabel.TabIndex = 2;
        overdueCaptionLabel.Text = "Overdue";
        //
        // completedCard
        //
        completedCard.BackColor = Color.White;
        completedCard.Controls.Add(completedValueLabel);
        completedCard.Controls.Add(completedCaptionLabel);
        completedCard.Controls.Add(completedIcon);
        completedCard.Dock = DockStyle.Fill;
        completedCard.Margin = new Padding(0, 0, 0, 12);
        completedCard.Name = "completedCard";
        completedCard.Padding = new Padding(14, 10, 8, 10);
        completedCard.TabIndex = 3;
        //
        // completedIcon
        //
        completedIcon.Dock = DockStyle.Left;
        completedIcon.Glyph = "\uE930";
        completedIcon.Name = "completedIcon";
        completedIcon.Size = new Size(40, 54);
        completedIcon.TabIndex = 0;
        completedIcon.Tone = StudyTrack.Helpers.Tone.Success;
        //
        // completedValueLabel
        //
        completedValueLabel.Dock = DockStyle.Fill;
        completedValueLabel.Font = new Font("Bahnschrift SemiBold", 18F, FontStyle.Regular, GraphicsUnit.Point);
        completedValueLabel.ForeColor = Color.FromArgb(31, 41, 55);
        completedValueLabel.Name = "completedValueLabel";
        completedValueLabel.Padding = new Padding(10, 0, 0, 0);
        completedValueLabel.TabIndex = 1;
        completedValueLabel.Text = "—";
        completedValueLabel.TextAlign = ContentAlignment.BottomLeft;
        //
        // completedCaptionLabel
        //
        completedCaptionLabel.AutoEllipsis = true;
        completedCaptionLabel.Dock = DockStyle.Bottom;
        completedCaptionLabel.ForeColor = Color.FromArgb(90, 90, 100);
        completedCaptionLabel.Name = "completedCaptionLabel";
        completedCaptionLabel.Padding = new Padding(10, 0, 0, 0);
        completedCaptionLabel.Size = new Size(150, 22);
        completedCaptionLabel.TabIndex = 2;
        completedCaptionLabel.Text = "Completed";
        //
        // bottomLayout
        //
        bottomLayout.ColumnCount = 2;
        bottomLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57F));
        bottomLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43F));
        bottomLayout.Controls.Add(deadlinesCard, 0, 0);
        bottomLayout.Controls.Add(coursesCard, 1, 0);
        bottomLayout.Dock = DockStyle.Fill;
        bottomLayout.Margin = new Padding(0);
        bottomLayout.Name = "bottomLayout";
        bottomLayout.RowCount = 1;
        bottomLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        bottomLayout.TabIndex = 3;
        //
        // deadlinesCard
        //
        deadlinesCard.BackColor = Color.White;
        deadlinesCard.Controls.Add(deadlineList);
        deadlinesCard.Controls.Add(deadlinesHeaderPanel);
        deadlinesCard.Dock = DockStyle.Fill;
        deadlinesCard.Margin = new Padding(0, 0, 12, 0);
        deadlinesCard.Name = "deadlinesCard";
        deadlinesCard.Padding = new Padding(16, 10, 16, 10);
        deadlinesCard.TabIndex = 0;
        //
        // deadlinesHeaderPanel
        //
        deadlinesHeaderPanel.Controls.Add(deadlinesTitleLabel);
        deadlinesHeaderPanel.Controls.Add(viewAllLink);
        deadlinesHeaderPanel.Dock = DockStyle.Top;
        deadlinesHeaderPanel.Name = "deadlinesHeaderPanel";
        deadlinesHeaderPanel.Size = new Size(400, 34);
        deadlinesHeaderPanel.TabIndex = 0;
        //
        // deadlinesTitleLabel
        //
        deadlinesTitleLabel.Dock = DockStyle.Fill;
        deadlinesTitleLabel.Font = new Font("Bahnschrift SemiBold", 12F, FontStyle.Regular, GraphicsUnit.Point);
        deadlinesTitleLabel.ForeColor = Color.FromArgb(31, 41, 55);
        deadlinesTitleLabel.Name = "deadlinesTitleLabel";
        deadlinesTitleLabel.TabIndex = 0;
        deadlinesTitleLabel.Text = "Upcoming deadlines";
        deadlinesTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // viewAllLink
        //
        viewAllLink.ActiveLinkColor = Color.FromArgb(15, 118, 110);
        viewAllLink.Dock = DockStyle.Right;
        viewAllLink.LinkBehavior = LinkBehavior.HoverUnderline;
        viewAllLink.LinkColor = Color.FromArgb(15, 118, 110);
        viewAllLink.Name = "viewAllLink";
        viewAllLink.Size = new Size(80, 34);
        viewAllLink.TabIndex = 1;
        viewAllLink.TabStop = true;
        viewAllLink.Text = "View all";
        viewAllLink.TextAlign = ContentAlignment.MiddleRight;
        viewAllLink.LinkClicked += ViewAllLink_LinkClicked;
        //
        // deadlineList
        //
        deadlineList.Dock = DockStyle.Fill;
        deadlineList.Name = "deadlineList";
        deadlineList.TabIndex = 1;
        //
        // coursesCard
        //
        coursesCard.BackColor = Color.White;
        coursesCard.Controls.Add(tasksPerCourseChart);
        coursesCard.Controls.Add(completionDonutChart);
        coursesCard.Controls.Add(coursesTitleLabel);
        coursesCard.Dock = DockStyle.Fill;
        coursesCard.Margin = new Padding(0);
        coursesCard.Name = "coursesCard";
        coursesCard.Padding = new Padding(16, 10, 16, 10);
        coursesCard.TabIndex = 1;
        //
        // coursesTitleLabel
        //
        coursesTitleLabel.Dock = DockStyle.Top;
        coursesTitleLabel.Font = new Font("Bahnschrift SemiBold", 12F, FontStyle.Regular, GraphicsUnit.Point);
        coursesTitleLabel.ForeColor = Color.FromArgb(31, 41, 55);
        coursesTitleLabel.Name = "coursesTitleLabel";
        coursesTitleLabel.Size = new Size(300, 34);
        coursesTitleLabel.TabIndex = 0;
        coursesTitleLabel.Text = "Tasks by course";
        coursesTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // tasksPerCourseChart
        //
        tasksPerCourseChart.Dock = DockStyle.Fill;
        tasksPerCourseChart.Name = "tasksPerCourseChart";
        tasksPerCourseChart.TabIndex = 1;
        //
        // completionDonutChart
        //
        completionDonutChart.Dock = DockStyle.Bottom;
        completionDonutChart.Name = "completionDonutChart";
        completionDonutChart.Size = new Size(300, 72);
        completionDonutChart.TabIndex = 2;
        //
        // DashboardControl
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 245, 247);
        Controls.Add(mainLayout);
        Font = new Font("Segoe UI Variable Text", 10F);
        Name = "DashboardControl";
        Padding = new Padding(32, 24, 32, 32);
        Size = new Size(900, 650);
        Load += DashboardControl_Load;
        VisibleChanged += DashboardControl_VisibleChanged;
        mainLayout.ResumeLayout(false);
        headerLayout.ResumeLayout(false);
        headerTextPanel.ResumeLayout(false);
        studyCard.ResumeLayout(false);
        nextUpCard.ResumeLayout(false);
        nextUpLayout.ResumeLayout(false);
        nextUpTextPanel.ResumeLayout(false);
        nextUpCoursePanel.ResumeLayout(false);
        nextUpProgressPanel.ResumeLayout(false);
        nextUpDaysPanel.ResumeLayout(false);
        statsLayout.ResumeLayout(false);
        totalCard.ResumeLayout(false);
        dueCard.ResumeLayout(false);
        overdueCard.ResumeLayout(false);
        completedCard.ResumeLayout(false);
        bottomLayout.ResumeLayout(false);
        deadlinesCard.ResumeLayout(false);
        deadlinesHeaderPanel.ResumeLayout(false);
        coursesCard.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private TableLayoutPanel mainLayout;
    private TableLayoutPanel headerLayout;
    private Panel headerTextPanel;
    private Label greetingLabel;
    private Label dateSummaryLabel;
    private CardPanel studyCard;
    private Label studyLabel;
    private IconBadge studyIcon;
    private CardPanel nextUpCard;
    private TableLayoutPanel nextUpLayout;
    private Panel nextUpTextPanel;
    private Label nextUpCaptionLabel;
    private Label nextUpTitleLabel;
    private Panel nextUpCoursePanel;
    private CourseDot nextUpCourseDot;
    private Label nextUpCourseLabel;
    private Panel nextUpProgressPanel;
    private ProgressLine nextUpProgress;
    private Label nextUpSubtasksLabel;
    private Panel nextUpDaysPanel;
    private Label daysValueLabel;
    private Label daysCaptionLabel;
    private Button openButton;
    private TableLayoutPanel statsLayout;
    private CardPanel totalCard;
    private Label totalValueLabel;
    private Label totalCaptionLabel;
    private IconBadge totalIcon;
    private CardPanel dueCard;
    private Label dueValueLabel;
    private Label dueCaptionLabel;
    private IconBadge dueIcon;
    private CardPanel overdueCard;
    private Label overdueValueLabel;
    private Label overdueCaptionLabel;
    private IconBadge overdueIcon;
    private CardPanel completedCard;
    private Label completedValueLabel;
    private Label completedCaptionLabel;
    private IconBadge completedIcon;
    private TableLayoutPanel bottomLayout;
    private CardPanel deadlinesCard;
    private BadgeList deadlineList;
    private Panel deadlinesHeaderPanel;
    private Label deadlinesTitleLabel;
    private LinkLabel viewAllLink;
    private CardPanel coursesCard;
    private TasksPerCourseChart tasksPerCourseChart;
    private CompletionDonutChart completionDonutChart;
    private Label coursesTitleLabel;
}
