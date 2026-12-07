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
            pblDangNhap.BackColor = Color.Transparent;
            pblDangNhap.BackgroundImage = (Image)resources.GetObject("pblDangNhap.BackgroundImage");
            pblDangNhap.BackgroundImageLayout = ImageLayout.Stretch;
            pblDangNhap.Controls.Add(btnDangNhap);
            pblDangNhap.Controls.Add(btnHuy);
            pblDangNhap.Controls.Add(picGif);
            pblDangNhap.Controls.Add(llbQuenMatKhau);
            pblDangNhap.Controls.Add(llbTaoTaiKhoan);
            pblDangNhap.Controls.Add(tb2);
            pblDangNhap.Controls.Add(tb1);
            pblDangNhap.Controls.Add(lb2);
            pblDangNhap.Controls.Add(lb1);
            pblDangNhap.Dock = DockStyle.Left;
            pblDangNhap.ForeColor = SystemColors.ActiveCaption;
            pblDangNhap.Location = new Point(0, 0);
            pblDangNhap.Name = "pblDangNhap";
            pblDangNhap.Size = new Size(478, 592);
            pblDangNhap.TabIndex = 0;
            // 
            // btnDangNhap
            // 
            btnDangNhap.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDangNhap.ForeColor = SystemColors.ActiveCaptionText;
            btnDangNhap.Location = new Point(292, 421);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(150, 28);
            btnDangNhap.TabIndex = 11;
            btnDangNhap.Text = "Đăng nhập";
            btnDangNhap.UseVisualStyleBackColor = true;
            btnDangNhap.Click += btnDangNhap_Click;
            // 
            // btnHuy
            // 
            btnHuy.ForeColor = SystemColors.ActiveCaptionText;
            btnHuy.Location = new Point(142, 422);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(144, 28);
            btnHuy.TabIndex = 10;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // picGif
            // 
            picGif.BackColor = Color.Black;
            picGif.BackgroundImageLayout = ImageLayout.Stretch;
            picGif.Image = (Image)resources.GetObject("picGif.Image");
            picGif.Location = new Point(102, 23);
            picGif.Name = "picGif";
            picGif.Size = new Size(250, 250);
            picGif.SizeMode = PictureBoxSizeMode.StretchImage;
            picGif.TabIndex = 9;
            picGif.TabStop = false;
            // 
            // llbQuenMatKhau
            // 
            llbQuenMatKhau.ActiveLinkColor = Color.SkyBlue;
            llbQuenMatKhau.AutoSize = true;
            llbQuenMatKhau.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            llbQuenMatKhau.ImageAlign = ContentAlignment.MiddleLeft;
            llbQuenMatKhau.Location = new Point(147, 465);
            llbQuenMatKhau.Name = "llbQuenMatKhau";
            llbQuenMatKhau.Size = new Size(145, 28);
            llbQuenMatKhau.TabIndex = 8;
            llbQuenMatKhau.TabStop = true;
            llbQuenMatKhau.Text = "Quên mật khẩu";
            llbQuenMatKhau.LinkClicked += llbQuenMatKhau_LinkClicked;
            // 
            // llbTaoTaiKhoan
            // 
            llbTaoTaiKhoan.ActiveLinkColor = Color.SkyBlue;
            llbTaoTaiKhoan.AutoSize = true;
            llbTaoTaiKhoan.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            llbTaoTaiKhoan.ImageAlign = ContentAlignment.MiddleLeft;
            llbTaoTaiKhoan.Location = new Point(307, 465);
            llbTaoTaiKhoan.Name = "llbTaoTaiKhoan";
            llbTaoTaiKhoan.Size = new Size(135, 28);
            llbTaoTaiKhoan.TabIndex = 7;
            llbTaoTaiKhoan.TabStop = true;
            llbTaoTaiKhoan.Text = "Tạo tài khoản ";
            llbTaoTaiKhoan.LinkClicked += llbTaoTaiKhoan_LinkClicked;
            // 
            // tb2
            // 
            tb2.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tb2.Location = new Point(145, 371);
            tb2.Name = "tb2";
            tb2.Size = new Size(302, 31);
            tb2.TabIndex = 6;
            // 
            // tb1
            // 
            tb1.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tb1.Location = new Point(147, 323);
            tb1.Name = "tb1";
            tb1.Size = new Size(300, 31);
            tb1.TabIndex = 5;
            // 
            // lb2
            // 
            lb2.AutoSize = true;
            lb2.BackColor = Color.Transparent;
            lb2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lb2.ForeColor = SystemColors.ActiveCaptionText;
            lb2.Location = new Point(41, 371);
            lb2.Name = "lb2";
            lb2.Size = new Size(108, 28);
            lb2.TabIndex = 1;
            lb2.Text = "Mật khẩu ";
            // 
            // lb1
            // 
            lb1.AutoSize = true;
            lb1.BackColor = Color.Transparent;
            lb1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lb1.ForeColor = SystemColors.ActiveCaptionText;
            lb1.Location = new Point(3, 323);
            lb1.Name = "lb1";
            lb1.Size = new Size(146, 28);
            lb1.TabIndex = 0;
            lb1.Text = "Tên tài khoản ";
            // 
            // frmDangNhap
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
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
        private LinkLabel llbQuenMatKhau;
        private LinkLabel llbTaoTaiKhoan;
        private PictureBox picGif;
        private Button btnDangNhap;
        private Button btnHuy;
    }
}