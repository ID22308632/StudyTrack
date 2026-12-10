namespace StudyTrack.Forms;

partial class StudyTimerControl
{
    private System.ComponentModel.IContainer components = null;
    private Label titleLabel;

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
        titleLabel = new Label();
        SuspendLayout();
        //
        // titleLabel
        //
        titleLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        titleLabel.AutoSize = false;
        titleLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point);
        titleLabel.ForeColor = Color.FromArgb(139, 30, 63);
        titleLabel.Location = new Point(32, 24);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(736, 64);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Study Timer";
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // StudyTimerControl
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 245, 247);
        Controls.Add(titleLabel);
        Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        Name = "StudyTimerControl";
        Padding = new Padding(32);
        Size = new Size(800, 600);
        ResumeLayout(false);
    }

    #endregion
}
