namespace QuanLyRapChieuPhim.GUI
{
    partial class frmDangNhap
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDangNhap));
            pblDangNhap = new Panel();
            btnDangNhap = new Button();
            btnHuy = new Button();
            picGif = new PictureBox();
            llbQuenMatKhau = new LinkLabel();
            llbTaoTaiKhoan = new LinkLabel();
            chkGhiNho = new CheckBox();
            tb2 = new TextBox();
            tb1 = new TextBox();
            lb2 = new Label();
            lb1 = new Label();
            pblDangNhap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picGif).BeginInit();
            SuspendLayout();
            // 
            // pblDangNhap
            // 
            pblDangNhap.BackColor = Color.FromArgb(48, 24, 32);
            pblDangNhap.Controls.Add(btnDangNhap);
            pblDangNhap.Controls.Add(btnHuy);
            pblDangNhap.Controls.Add(picGif);
            pblDangNhap.Controls.Add(llbQuenMatKhau);
            pblDangNhap.Controls.Add(llbTaoTaiKhoan);
            pblDangNhap.Controls.Add(chkGhiNho);
            pblDangNhap.Controls.Add(tb2);
            pblDangNhap.Controls.Add(tb1);
            pblDangNhap.Controls.Add(lb2);
            pblDangNhap.Controls.Add(lb1);
            pblDangNhap.Dock = DockStyle.Left;
            pblDangNhap.ForeColor = Color.FromArgb(255, 247, 232);
            pblDangNhap.Location = new Point(0, 0);
            pblDangNhap.Name = "pblDangNhap";
            pblDangNhap.Size = new Size(478, 592);
            pblDangNhap.TabIndex = 0;
            // 
            // btnDangNhap
            // 
            btnDangNhap.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDangNhap.BackColor = Color.FromArgb(193, 34, 57);
            btnDangNhap.FlatStyle = FlatStyle.Flat;
            btnDangNhap.FlatAppearance.BorderSize = 0;
            btnDangNhap.ForeColor = Color.White;
            btnDangNhap.Location = new Point(188, 450);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(258, 46);
            btnDangNhap.TabIndex = 8;
            btnDangNhap.Text = "Đăng nhập";
            btnDangNhap.UseVisualStyleBackColor = false;
            btnDangNhap.Click += btnDangNhap_Click;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.FromArgb(27, 74, 64);
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.FlatAppearance.BorderSize = 0;
            btnHuy.ForeColor = Color.White;
            btnHuy.Location = new Point(32, 450);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(144, 46);
            btnHuy.TabIndex = 9;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click;
            // 
            // picGif
            // 
            picGif.BackColor = Color.Black;
            picGif.BackgroundImageLayout = ImageLayout.Stretch;
            picGif.Image = (Image)resources.GetObject("picGif.Image");
            picGif.Location = new Point(126, 42);
            picGif.Name = "picGif";
            picGif.Size = new Size(226, 226);
            picGif.SizeMode = PictureBoxSizeMode.StretchImage;
            picGif.TabIndex = 9;
            picGif.TabStop = false;
            // 
            // llbQuenMatKhau
            // 
            llbQuenMatKhau.ActiveLinkColor = Color.FromArgb(255, 218, 143);
            llbQuenMatKhau.LinkColor = Color.FromArgb(255, 231, 186);
            llbQuenMatKhau.VisitedLinkColor = Color.FromArgb(255, 231, 186);
            llbQuenMatKhau.LinkBehavior = LinkBehavior.HoverUnderline;
            llbQuenMatKhau.AutoSize = false;
            llbQuenMatKhau.TextAlign = ContentAlignment.MiddleLeft;
            llbQuenMatKhau.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            llbQuenMatKhau.ImageAlign = ContentAlignment.MiddleLeft;
            llbQuenMatKhau.Location = new Point(32, 520);
            llbQuenMatKhau.Name = "llbQuenMatKhau";
            llbQuenMatKhau.Size = new Size(196, 32);
            llbQuenMatKhau.TabIndex = 10;
            llbQuenMatKhau.TabStop = true;
            llbQuenMatKhau.Text = "Quên mật khẩu";
            llbQuenMatKhau.LinkClicked += llbQuenMatKhau_LinkClicked;
            // 
            // llbTaoTaiKhoan
            // 
            llbTaoTaiKhoan.ActiveLinkColor = Color.FromArgb(255, 218, 143);
            llbTaoTaiKhoan.LinkColor = Color.FromArgb(255, 231, 186);
            llbTaoTaiKhoan.VisitedLinkColor = Color.FromArgb(255, 231, 186);
            llbTaoTaiKhoan.LinkBehavior = LinkBehavior.HoverUnderline;
            llbTaoTaiKhoan.AutoSize = false;
            llbTaoTaiKhoan.TextAlign = ContentAlignment.MiddleRight;
            llbTaoTaiKhoan.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            llbTaoTaiKhoan.ImageAlign = ContentAlignment.MiddleLeft;
            llbTaoTaiKhoan.Location = new Point(250, 520);
            llbTaoTaiKhoan.Name = "llbTaoTaiKhoan";
            llbTaoTaiKhoan.Size = new Size(196, 32);
            llbTaoTaiKhoan.TabIndex = 11;
            llbTaoTaiKhoan.TabStop = true;
            llbTaoTaiKhoan.Text = "Tạo tài khoản";
            llbTaoTaiKhoan.LinkClicked += llbTaoTaiKhoan_LinkClicked;
            // 
            // chkGhiNho
            //
            chkGhiNho.AutoSize = true;
            chkGhiNho.BackColor = Color.Transparent;
            chkGhiNho.Cursor = Cursors.Hand;
            chkGhiNho.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkGhiNho.ForeColor = Color.FromArgb(255, 247, 232);
            chkGhiNho.Location = new Point(177, 406);
            chkGhiNho.Name = "chkGhiNho";
            chkGhiNho.TabIndex = 7;
            chkGhiNho.Text = "Ghi nhớ mật khẩu";
            chkGhiNho.UseVisualStyleBackColor = false;
            //
            // tb2
            // 
            tb2.BackColor = Color.FromArgb(255, 248, 236);
            tb2.ForeColor = Color.FromArgb(47, 24, 29);
            tb2.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tb2.Location = new Point(177, 359);
            tb2.Name = "tb2";
            tb2.Size = new Size(269, 31);
            tb2.TabIndex = 6;
            // 
            // tb1
            // 
            tb1.BackColor = Color.FromArgb(255, 248, 236);
            tb1.ForeColor = Color.FromArgb(47, 24, 29);
            tb1.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tb1.Location = new Point(177, 305);
            tb1.Name = "tb1";
            tb1.Size = new Size(269, 31);
            tb1.TabIndex = 5;
            // 
            // lb2
            // 
            lb2.AutoSize = true;
            lb2.BackColor = Color.Transparent;
            lb2.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lb2.ForeColor = Color.FromArgb(255, 247, 232);
            lb2.Location = new Point(32, 361);
            lb2.Name = "lb2";
            lb2.Size = new Size(108, 28);
            lb2.TabIndex = 1;
            lb2.Text = "Mật khẩu";
            // 
            // lb1
            // 
            lb1.AutoSize = true;
            lb1.BackColor = Color.Transparent;
            lb1.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lb1.ForeColor = Color.FromArgb(255, 247, 232);
            lb1.Location = new Point(32, 307);
            lb1.Name = "lb1";
            lb1.Size = new Size(146, 28);
            lb1.TabIndex = 0;
            lb1.Text = "Tên tài khoản";
            // 
            // frmDangNhap
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            DoubleBuffered = true;
            ClientSize = new Size(1053, 592);
            Controls.Add(pblDangNhap);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmDangNhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CINEMA STAR";
            pblDangNhap.ResumeLayout(false);
            pblDangNhap.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picGif).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pblDangNhap;
        private Label lb1;
        private Label lb2;
   

        private TextBox tb1;
        private TextBox tb2;
        private CheckBox chkGhiNho;
        private LinkLabel llbQuenMatKhau;
        private LinkLabel llbTaoTaiKhoan;
        private PictureBox picGif;
        private Button btnDangNhap;
        private Button btnHuy;
    }
}