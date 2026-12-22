namespace QuanLyRapChieuPhim.GUI;

partial class frmTaiKhoan
{
    private Panel viewport;
    private Panel sidebar;
    private Panel content;
    private Button btnQuayLai;
    private Label title;

    private void InitializeComponent()
    {
        viewport = new Panel();
        sidebar = new Panel();
        content = new Panel();
        btnQuayLai = new Button();
        title = new Label();
        viewport.SuspendLayout();
        SuspendLayout();
        viewport.AutoScroll = true;
        viewport.Dock = DockStyle.Fill;
        viewport.Name = "viewport";
        viewport.Controls.Add(sidebar);
        viewport.Controls.Add(content);
        viewport.Controls.Add(btnQuayLai);
        viewport.Controls.Add(title);
        sidebar.BackColor = Color.FromArgb(28, 16, 22);
        sidebar.Location = new Point(24, 80);
        sidebar.Name = "sidebar";
        sidebar.Size = new Size(238, 488);
        sidebar.TabIndex = 0;
        content.BackColor = Color.FromArgb(59, 29, 37);
        content.Location = new Point(280, 80);
        content.Name = "content";
        content.Size = new Size(800, 488);
        content.TabIndex = 1;
        btnQuayLai.Name = "btnQuayLai";
        btnQuayLai.Text = "Quay lại";
        btnQuayLai.Location = new Point(952, 20);
        btnQuayLai.Size = new Size(128, 40);
        btnQuayLai.TabIndex = 2;
        btnQuayLai.BackColor = Color.FromArgb(27, 74, 64);
        btnQuayLai.FlatStyle = FlatStyle.Flat;
        btnQuayLai.FlatAppearance.BorderSize = 0;
        btnQuayLai.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnQuayLai.Cursor = Cursors.Hand;
        btnQuayLai.Click += Back_Click;
        title.Text = "CINESTAR    /    TÀI KHOẢN CỦA TÔI";
        title.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        title.ForeColor = Color.FromArgb(255, 247, 232);
        title.Location = new Point(24, 20);
        title.Size = new Size(700, 40);
        title.TextAlign = ContentAlignment.MiddleLeft;
        title.AutoEllipsis = true;
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96F, 96F);
        BackColor = Color.FromArgb(28, 16, 22);
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 10F);
        ClientSize = new Size(1104, 592);
        Name = "frmTaiKhoan";
        Text = "Tài khoản của tôi • Cinestar";
        Controls.Add(viewport);
        viewport.ResumeLayout(false);
        ResumeLayout(false);
    }
}
