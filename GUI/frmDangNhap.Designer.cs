using System.Drawing;
using System.Windows.Forms;

namespace QuanLyRapChieuPhim.GUI
{
    partial class frmDangNhap
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblTieuDe = new Label();
            lblPhuDe = new Label();
            lblTenDangNhap = new Label();
            txtTenDangNhap = new TextBox();
            lblMatKhau = new Label();
            txtMatKhau = new TextBox();
            btnDangNhap = new Button();
            lblThongBao = new Label();
            lblTaiKhoanMau = new Label();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(52, 86, 175);
            pnlHeader.Controls.Add(lblPhuDe);
            pnlHeader.Controls.Add(lblTieuDe);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(480, 150);
            pnlHeader.TabIndex = 0;
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point);
            lblTieuDe.ForeColor = Color.White;
            lblTieuDe.Location = new Point(40, 30);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(256, 50);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "ĐĂNG NHẬP";
            // 
            // lblPhuDe
            // 
            lblPhuDe.AutoSize = true;
            lblPhuDe.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblPhuDe.ForeColor = Color.WhiteSmoke;
            lblPhuDe.Location = new Point(44, 88);
            lblPhuDe.Name = "lblPhuDe";
            lblPhuDe.Size = new Size(227, 23);
            lblPhuDe.TabIndex = 1;
            lblPhuDe.Text = "Đăng nhập để tiếp tục";
            // 
            // lblTenDangNhap
            // 
            lblTenDangNhap.AutoSize = true;
            lblTenDangNhap.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            lblTenDangNhap.ForeColor = Color.FromArgb(45, 22, 68);
            lblTenDangNhap.Location = new Point(42, 184);
            lblTenDangNhap.Name = "lblTenDangNhap";
            lblTenDangNhap.Size = new Size(116, 23);
            lblTenDangNhap.TabIndex = 1;
            lblTenDangNhap.Text = "Tên đăng nhập";
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            txtTenDangNhap.Location = new Point(42, 212);
            txtTenDangNhap.MaxLength = 50;
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(396, 32);
            txtTenDangNhap.TabIndex = 0;
            // 
            // lblMatKhau
            // 
            lblMatKhau.AutoSize = true;
            lblMatKhau.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            lblMatKhau.ForeColor = Color.FromArgb(45, 22, 68);
            lblMatKhau.Location = new Point(42, 271);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Size = new Size(76, 23);
            lblMatKhau.TabIndex = 3;
            lblMatKhau.Text = "Mật khẩu";
            // 
            // txtMatKhau
            // 
            txtMatKhau.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            txtMatKhau.Location = new Point(42, 299);
            txtMatKhau.MaxLength = 128;
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.PasswordChar = '●';
            txtMatKhau.Size = new Size(396, 32);
            txtMatKhau.TabIndex = 1;
            // 
            // btnDangNhap
            // 
            btnDangNhap.BackColor = Color.FromArgb(243, 234, 40);
            btnDangNhap.FlatAppearance.BorderSize = 0;
            btnDangNhap.FlatStyle = FlatStyle.Flat;
            btnDangNhap.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
            btnDangNhap.ForeColor = Color.FromArgb(45, 22, 68);
            btnDangNhap.Location = new Point(42, 366);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(396, 48);
            btnDangNhap.TabIndex = 2;
            btnDangNhap.Text = "ĐĂNG NHẬP";
            btnDangNhap.UseVisualStyleBackColor = false;
            btnDangNhap.Click += btnDangNhap_Click;
            // 
            // lblThongBao
            // 
            lblThongBao.ForeColor = Color.Crimson;
            lblThongBao.Location = new Point(42, 421);
            lblThongBao.Name = "lblThongBao";
            lblThongBao.Size = new Size(396, 38);
            lblThongBao.TabIndex = 4;
            lblThongBao.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTaiKhoanMau
            // 
            lblTaiKhoanMau.ForeColor = Color.FromArgb(90, 90, 105);
            lblTaiKhoanMau.Location = new Point(42, 470);
            lblTaiKhoanMau.Name = "lblTaiKhoanMau";
            lblTaiKhoanMau.Size = new Size(396, 35);
            lblTaiKhoanMau.TabIndex = 5;
            lblTaiKhoanMau.Text = "Test: khachhang1 / 123456  |  admin / 123456";
            lblTaiKhoanMau.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // frmDangNhap
            // 
            AcceptButton = btnDangNhap;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(480, 530);
            Controls.Add(lblTaiKhoanMau);
            Controls.Add(lblThongBao);
            Controls.Add(btnDangNhap);
            Controls.Add(txtMatKhau);
            Controls.Add(lblMatKhau);
            Controls.Add(txtTenDangNhap);
            Controls.Add(lblTenDangNhap);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmDangNhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTieuDe;
        private Label lblPhuDe;
        private Label lblTenDangNhap;
        private TextBox txtTenDangNhap;
        private Label lblMatKhau;
        private TextBox txtMatKhau;
        private Button btnDangNhap;
        private Label lblThongBao;
        private Label lblTaiKhoanMau;
    }
}
