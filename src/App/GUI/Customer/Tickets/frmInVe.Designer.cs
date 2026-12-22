#nullable disable
namespace Cinema.GUI.Forms.SqlServer;

partial class frmInVe
{
    private Panel viewport;
    private PictureBox preview;

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(28, 16, 22);
        ClientSize = new Size(588, 815);
        MinimumSize = new Size(390, 400);
        viewport = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        preview = new PictureBox { SizeMode = PictureBoxSizeMode.Zoom };
        viewport.Controls.Add(preview);
        Controls.Add(viewport);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true,
            FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(10), BackColor = CinemaTheme.Surface };
        var close = CinemaTheme.Action("Đóng");
        close.DialogResult = DialogResult.Cancel;
        CancelButton = close;
        ButtonIcons.Attach(close, ButtonIcons.Clear);
        var save = CinemaTheme.Action("Lưu ảnh vé", true);
        ButtonIcons.Attach(save, ButtonIcons.Save);
        save.Click += SaveTicket;
        actions.Controls.AddRange([close, save]);
        Controls.Add(actions);
        ResumeLayout(true);
    }
}
