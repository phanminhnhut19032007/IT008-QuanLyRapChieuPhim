#nullable disable

namespace Cinema.GUI.Forms.SqlServer;

partial class frmDangNhap
{
    private void InitializeComponent()
    {
        tlpChinh = new TableLayoutPanel();
        tlpTaiKhoan = new TableLayoutPanel();
        lblTenDangNhap = new Label();
        txtTenDangNhap = new TextBox();
        lblMatKhau = new Label();
        txtMatKhau = new TextBox();
        flpThaoTac = new FlowLayoutPanel();
        btnDangNhap = new Button();
        btnQuayLai = new Button();
        tlpChinh.SuspendLayout();
        tlpTaiKhoan.SuspendLayout();
        flpThaoTac.SuspendLayout();
        SuspendLayout();
        // 
        // tlpChinh
        // 
        tlpChinh.ColumnCount = 1;
        tlpChinh.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpChinh.Controls.Add(tlpTaiKhoan, 0, 0);
        tlpChinh.Controls.Add(flpThaoTac, 0, 1);
        tlpChinh.Dock = DockStyle.Fill;
        tlpChinh.Location = new Point(0, 0);
        tlpChinh.Margin = new Padding(0);
        tlpChinh.Name = "tlpChinh";
        tlpChinh.Padding = new Padding(16);
        tlpChinh.RowCount = 2;
        tlpChinh.RowStyles.Add(new RowStyle());
        tlpChinh.RowStyles.Add(new RowStyle());
        tlpChinh.Size = new Size(546, 370);
        tlpChinh.TabIndex = 0;
        // 
        // tlpTaiKhoan
        // 
        tlpTaiKhoan.AutoSize = true;
        tlpTaiKhoan.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpTaiKhoan.ColumnCount = 2;
        tlpTaiKhoan.ColumnStyles.Add(new ColumnStyle());
        tlpTaiKhoan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpTaiKhoan.Controls.Add(lblTenDangNhap, 0, 0);
        tlpTaiKhoan.Controls.Add(txtTenDangNhap, 1, 0);
        tlpTaiKhoan.Controls.Add(lblMatKhau, 0, 1);
        tlpTaiKhoan.Controls.Add(txtMatKhau, 1, 1);
        tlpTaiKhoan.Dock = DockStyle.Fill;
        tlpTaiKhoan.Location = new Point(16, 16);
        tlpTaiKhoan.Margin = new Padding(0);
        tlpTaiKhoan.Name = "tlpTaiKhoan";
        tlpTaiKhoan.RowCount = 2;
        tlpTaiKhoan.RowStyles.Add(new RowStyle());
        tlpTaiKhoan.RowStyles.Add(new RowStyle());
        tlpTaiKhoan.Size = new Size(514, 72);
        tlpTaiKhoan.TabIndex = 0;
        // 
        // lblTenDangNhap
        // 
        lblTenDangNhap.Anchor = AnchorStyles.Left;
        lblTenDangNhap.AutoSize = true;
        lblTenDangNhap.Location = new Point(3, 6);
        lblTenDangNhap.Margin = new Padding(3, 5, 6, 5);
        lblTenDangNhap.Name = "lblTenDangNhap";
        lblTenDangNhap.Size = new Size(124, 23);
        lblTenDangNhap.TabIndex = 0;
        lblTenDangNhap.Text = "Tên đăng nhập";
        lblTenDangNhap.UseMnemonic = false;
        // 
        // txtTenDangNhap
        // 
        txtTenDangNhap.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtTenDangNhap.Location = new Point(136, 3);
        txtTenDangNhap.MaxLength = 50;
        txtTenDangNhap.Name = "txtTenDangNhap";
        txtTenDangNhap.Size = new Size(375, 30);
        txtTenDangNhap.TabIndex = 1;
        // 
        // lblMatKhau
        // 
        lblMatKhau.Anchor = AnchorStyles.Left;
        lblMatKhau.AutoSize = true;
        lblMatKhau.Location = new Point(3, 42);
        lblMatKhau.Margin = new Padding(3, 5, 6, 5);
        lblMatKhau.Name = "lblMatKhau";
        lblMatKhau.Size = new Size(82, 23);
        lblMatKhau.TabIndex = 2;
        lblMatKhau.Text = "Mật khẩu";
        lblMatKhau.UseMnemonic = false;
        // 
        // txtMatKhau
        // 
        txtMatKhau.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtMatKhau.Location = new Point(136, 39);
        txtMatKhau.MaxLength = 256;
        txtMatKhau.Name = "txtMatKhau";
        txtMatKhau.Size = new Size(375, 30);
        txtMatKhau.TabIndex = 3;
        txtMatKhau.UseSystemPasswordChar = true;
        // 
        // flpThaoTac
        // 
        flpThaoTac.AutoSize = true;
        flpThaoTac.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpThaoTac.Controls.Add(btnDangNhap);
        flpThaoTac.Controls.Add(btnQuayLai);
        flpThaoTac.Dock = DockStyle.Fill;
        flpThaoTac.Location = new Point(19, 91);
        flpThaoTac.Name = "flpThaoTac";
        flpThaoTac.Size = new Size(508, 260);
        flpThaoTac.TabIndex = 1;
        // 
        // btnDangNhap
        // 
        btnDangNhap.AutoSize = true;
        btnDangNhap.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnDangNhap.Location = new Point(3, 3);
        btnDangNhap.Name = "btnDangNhap";
        btnDangNhap.Padding = new Padding(6, 2, 6, 2);
        btnDangNhap.Size = new Size(120, 37);
        btnDangNhap.TabIndex = 0;
        btnDangNhap.Text = "Đăng nhập";
        btnDangNhap.Click += BtnDangNhap_Click;
        // 
        // btnQuayLai
        // 
        btnQuayLai.AutoSize = true;
        btnQuayLai.DialogResult = DialogResult.Cancel;
        btnQuayLai.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnQuayLai.Location = new Point(129, 3);
        btnQuayLai.Name = "btnQuayLai";
        btnQuayLai.Padding = new Padding(6, 2, 6, 2);
        btnQuayLai.Size = new Size(97, 37);
        btnQuayLai.TabIndex = 1;
        btnQuayLai.Text = "Quay lại";
        // 
        // frmDangNhap
        // 
        AcceptButton = btnDangNhap;
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = SystemColors.Control;
        CancelButton = btnQuayLai;
        ClientSize = new Size(546, 370);
        Controls.Add(tlpChinh);
        Font = new Font("Segoe UI", 10F);
        ForeColor = SystemColors.ControlText;
        MinimumSize = new Size(510, 320);
        Name = "frmDangNhap";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Đăng nhập";
        tlpChinh.ResumeLayout(false);
        tlpChinh.PerformLayout();
        tlpTaiKhoan.ResumeLayout(false);
        tlpTaiKhoan.PerformLayout();
        flpThaoTac.ResumeLayout(false);
        flpThaoTac.PerformLayout();
        ResumeLayout(false);
    }

    private TableLayoutPanel tlpChinh;
    private TableLayoutPanel tlpTaiKhoan;
    private TextBox txtTenDangNhap;
    private TextBox txtMatKhau;
    private Label lblTenDangNhap;
    private Label lblMatKhau;
    private Button btnDangNhap;
    private Button btnQuayLai;
    private FlowLayoutPanel flpThaoTac;
}
