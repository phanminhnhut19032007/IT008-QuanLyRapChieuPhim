namespace QuanLyRapChieuPhim.GUI
{
    partial class frmKhachHang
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            lblTieuDe = new Label();
            pnlTop = new Panel();
            lblTimKiem = new Label();
            txtTimKiemSDT = new TextBox();
            lblLocTrangThai = new Label();
            cboTrangThai = new ComboBox();
            btnLamMoi = new Button();
            pnlDanhSach = new Panel();
            dgvKhachHang = new DataGridView();
            MaKH = new DataGridViewTextBoxColumn();
            HoTen = new DataGridViewTextBoxColumn();
            SDT = new DataGridViewTextBoxColumn();
            Email = new DataGridViewTextBoxColumn();
            DiemTichLuy = new DataGridViewTextBoxColumn();
            TrangThai = new DataGridViewTextBoxColumn();
            pnlChiTiet = new Panel();
            button1 = new Button();
            lblTieuDeChiTiet = new Label();
            lblMaKH = new Label();
            txtMaKH = new TextBox();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblSDT = new Label();
            txtSDT = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblDiemTichLuy = new Label();
            txtDiemTichLuy = new TextBox();
            pnlPhanCach = new Panel();
            lblTrangThaiTK = new Label();
            pictureBox1 = new PictureBox();
            pnlTop.SuspendLayout();
            pnlDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).BeginInit();
            pnlChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.White;
            lblTieuDe.Location = new Point(118, 22);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(358, 41);
            lblTieuDe.TabIndex = 3;
            lblTieuDe.Text = "QUẢN LÝ KHÁCH HÀNG";
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(118, 24, 42);
            pnlTop.Controls.Add(lblTimKiem);
            pnlTop.Controls.Add(txtTimKiemSDT);
            pnlTop.Controls.Add(lblLocTrangThai);
            pnlTop.Controls.Add(cboTrangThai);
            pnlTop.Controls.Add(btnLamMoi);
            pnlTop.Location = new Point(32, 91);
            pnlTop.Margin = new Padding(3, 4, 3, 4);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1201, 89);
            pnlTop.TabIndex = 2;
            pnlTop.Paint += pnlTop_Paint;
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.BackColor = Color.Transparent;
            lblTimKiem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTimKiem.ForeColor = Color.White;
            lblTimKiem.Location = new Point(25, 32);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(174, 23);
            lblTimKiem.TabIndex = 0;
            lblTimKiem.Text = "Tìm kiếm SĐT / Tên:";
            // 
            // txtTimKiemSDT
            // 
            txtTimKiemSDT.Font = new Font("Segoe UI", 10.5F);
            txtTimKiemSDT.Location = new Point(206, 25);
            txtTimKiemSDT.Margin = new Padding(3, 4, 3, 4);
            txtTimKiemSDT.MaxLength = 100;
            txtTimKiemSDT.Name = "txtTimKiemSDT";
            txtTimKiemSDT.Size = new Size(342, 31);
            txtTimKiemSDT.TabIndex = 1;
            txtTimKiemSDT.TextChanged += txtTimKiemSDT_TextChanged;
            txtTimKiemSDT.KeyDown += txtTimKiemSDT_KeyDown;
            // 
            // lblLocTrangThai
            // 
            lblLocTrangThai.AutoSize = true;
            lblLocTrangThai.BackColor = Color.Transparent;
            lblLocTrangThai.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblLocTrangThai.ForeColor = Color.White;
            lblLocTrangThai.Location = new Point(597, 32);
            lblLocTrangThai.Name = "lblLocTrangThai";
            lblLocTrangThai.Size = new Size(97, 23);
            lblLocTrangThai.TabIndex = 2;
            lblLocTrangThai.Text = "Trạng thái:";
            // 
            // cboTrangThai
            // 
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Font = new Font("Segoe UI", 10F);
            cboTrangThai.Items.AddRange(new object[] { "Tất cả", "Hoạt động", "Bị khóa" });
            cboTrangThai.Location = new Point(697, 25);
            cboTrangThai.Margin = new Padding(3, 4, 3, 4);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(251, 31);
            cboTrangThai.TabIndex = 3;
            cboTrangThai.SelectedIndexChanged += cboTrangThai_SelectedIndexChanged;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.FromArgb(27, 74, 64);
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(991, 18);
            btnLamMoi.Margin = new Padding(3, 4, 3, 4);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(187, 51);
            btnLamMoi.TabIndex = 4;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // pnlDanhSach
            // 
            pnlDanhSach.BackColor = Color.FromArgb(48, 24, 32);
            pnlDanhSach.Controls.Add(dgvKhachHang);
            pnlDanhSach.Location = new Point(32, 204);
            pnlDanhSach.Margin = new Padding(3, 4, 3, 4);
            pnlDanhSach.Name = "pnlDanhSach";
            pnlDanhSach.Padding = new Padding(16, 19, 16, 19);
            pnlDanhSach.Size = new Size(848, 439);
            pnlDanhSach.TabIndex = 1;
            pnlDanhSach.Paint += pnlCard_Paint;
            // 
            // dgvKhachHang
            // 
            dgvKhachHang.AllowUserToAddRows = false;
            dgvKhachHang.AllowUserToDeleteRows = false;
            dgvKhachHang.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(48, 24, 32);
            dgvKhachHang.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvKhachHang.AutoGenerateColumns = false;
            dgvKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhachHang.BackgroundColor = Color.FromArgb(41, 20, 28);
            dgvKhachHang.BorderStyle = BorderStyle.None;
            dgvKhachHang.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvKhachHang.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(79, 34, 44);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(79, 34, 44);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvKhachHang.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvKhachHang.ColumnHeadersHeight = 40;
            dgvKhachHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(41, 20, 28);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(255, 247, 232);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(130, 31, 52);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(255, 247, 232);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvKhachHang.DefaultCellStyle = dataGridViewCellStyle3;
            dgvKhachHang.Dock = DockStyle.Fill;
            dgvKhachHang.EnableHeadersVisualStyles = false;
            dgvKhachHang.GridColor = Color.FromArgb(130, 82, 78);
            dgvKhachHang.Location = new Point(16, 19);
            dgvKhachHang.Margin = new Padding(3, 4, 3, 4);
            dgvKhachHang.MultiSelect = false;
            dgvKhachHang.Name = "dgvKhachHang";
            dgvKhachHang.Columns.AddRange(new DataGridViewColumn[] { MaKH, HoTen, SDT, Email, DiemTichLuy, TrangThai });
            dgvKhachHang.ReadOnly = true;
            dgvKhachHang.RowHeadersVisible = false;
            dgvKhachHang.RowHeadersWidth = 51;
            dgvKhachHang.RowTemplate.Height = 36;
            dgvKhachHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhachHang.Size = new Size(816, 401);
            dgvKhachHang.TabIndex = 0;
            dgvKhachHang.DataBindingComplete += dgvKhachHang_DataBindingComplete;
            dgvKhachHang.SelectionChanged += dgvKhachHang_SelectionChanged;
            // 
            // MaKH
            // 
            MaKH.DataPropertyName = "MaKH";
            MaKH.HeaderText = "Mã KH";
            MaKH.Name = "MaKH";
            MaKH.ReadOnly = true;
            MaKH.FillWeight = 12F;
            // 
            // HoTen
            // 
            HoTen.DataPropertyName = "HoTen";
            HoTen.HeaderText = "Họ và tên";
            HoTen.Name = "HoTen";
            HoTen.ReadOnly = true;
            HoTen.FillWeight = 24F;
            // 
            // SDT
            // 
            SDT.DataPropertyName = "SoDienThoai";
            SDT.HeaderText = "Số điện thoại";
            SDT.Name = "SDT";
            SDT.ReadOnly = true;
            SDT.FillWeight = 18F;
            // 
            // Email
            // 
            Email.DataPropertyName = "Email";
            Email.HeaderText = "Email";
            Email.Name = "Email";
            Email.ReadOnly = true;
            Email.FillWeight = 25F;
            // 
            // DiemTichLuy
            // 
            DiemTichLuy.DataPropertyName = "DiemTichLuy";
            DiemTichLuy.HeaderText = "Điểm tích lũy";
            DiemTichLuy.Name = "DiemTichLuy";
            DiemTichLuy.ReadOnly = true;
            DiemTichLuy.FillWeight = 13F;
            // 
            // TrangThai
            // 
            TrangThai.DataPropertyName = "TrangThai";
            TrangThai.HeaderText = "Trạng thái";
            TrangThai.Name = "TrangThai";
            TrangThai.ReadOnly = true;
            TrangThai.FillWeight = 16F;
            // 
            // pnlChiTiet
            // 
            pnlChiTiet.BackColor = Color.FromArgb(48, 24, 32);
            pnlChiTiet.ForeColor = Color.FromArgb(229, 206, 197);
            pnlChiTiet.Controls.Add(button1);
            pnlChiTiet.Controls.Add(lblTieuDeChiTiet);
            pnlChiTiet.Controls.Add(lblMaKH);
            pnlChiTiet.Controls.Add(txtMaKH);
            pnlChiTiet.Controls.Add(lblHoTen);
            pnlChiTiet.Controls.Add(txtHoTen);
            pnlChiTiet.Controls.Add(lblSDT);
            pnlChiTiet.Controls.Add(txtSDT);
            pnlChiTiet.Controls.Add(lblEmail);
            pnlChiTiet.Controls.Add(txtEmail);
            pnlChiTiet.Controls.Add(lblDiemTichLuy);
            pnlChiTiet.Controls.Add(txtDiemTichLuy);
            pnlChiTiet.Controls.Add(pnlPhanCach);
            pnlChiTiet.Controls.Add(lblTrangThaiTK);
            pnlChiTiet.Location = new Point(908, 204);
            pnlChiTiet.Margin = new Padding(3, 4, 3, 4);
            pnlChiTiet.Name = "pnlChiTiet";
            pnlChiTiet.Size = new Size(325, 439);
            pnlChiTiet.TabIndex = 0;
            pnlChiTiet.Paint += pnlCard_Paint;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(193, 34, 57);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Enabled = false;
            button1.ForeColor = Color.White;
            button1.Location = new Point(23, 379);
            button1.Name = "button1";
            button1.Size = new Size(279, 48);
            button1.TabIndex = 15;
            button1.Text = "Khóa Tài Khoản";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // lblTieuDeChiTiet
            // 
            lblTieuDeChiTiet.AutoSize = true;
            lblTieuDeChiTiet.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTieuDeChiTiet.ForeColor = Color.FromArgb(255, 218, 143);
            lblTieuDeChiTiet.Location = new Point(23, 19);
            lblTieuDeChiTiet.Name = "lblTieuDeChiTiet";
            lblTieuDeChiTiet.Size = new Size(210, 28);
            lblTieuDeChiTiet.TabIndex = 0;
            lblTieuDeChiTiet.Text = "THÔNG TIN CHI TIẾT";
            // 
            // lblMaKH
            // 
            lblMaKH.AutoSize = true;
            lblMaKH.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMaKH.Location = new Point(23, 62);
            lblMaKH.Name = "lblMaKH";
            lblMaKH.Size = new Size(115, 20);
            lblMaKH.TabIndex = 1;
            lblMaKH.Text = "Mã khách hàng";
            // 
            // txtMaKH
            // 
            txtMaKH.Location = new Point(23, 86);
            txtMaKH.Margin = new Padding(3, 4, 3, 4);
            txtMaKH.Name = "txtMaKH";
            txtMaKH.BackColor = Color.FromArgb(36, 20, 28);
            txtMaKH.BorderStyle = BorderStyle.FixedSingle;
            txtMaKH.ForeColor = Color.FromArgb(255, 247, 232);
            txtMaKH.ReadOnly = true;
            txtMaKH.Size = new Size(279, 27);
            txtMaKH.TabIndex = 2;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHoTen.Location = new Point(23, 119);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(76, 20);
            lblHoTen.TabIndex = 3;
            lblHoTen.Text = "Họ và tên";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(23, 143);
            txtHoTen.Margin = new Padding(3, 4, 3, 4);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.BackColor = Color.FromArgb(36, 20, 28);
            txtHoTen.BorderStyle = BorderStyle.FixedSingle;
            txtHoTen.ForeColor = Color.FromArgb(255, 247, 232);
            txtHoTen.ReadOnly = true;
            txtHoTen.Size = new Size(279, 27);
            txtHoTen.TabIndex = 4;
            // 
            // lblSDT
            // 
            lblSDT.AutoSize = true;
            lblSDT.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSDT.Location = new Point(23, 175);
            lblSDT.Name = "lblSDT";
            lblSDT.Size = new Size(100, 20);
            lblSDT.TabIndex = 5;
            lblSDT.Text = "Số điện thoại";
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(23, 199);
            txtSDT.Margin = new Padding(3, 4, 3, 4);
            txtSDT.Name = "txtSDT";
            txtSDT.BackColor = Color.FromArgb(36, 20, 28);
            txtSDT.BorderStyle = BorderStyle.FixedSingle;
            txtSDT.ForeColor = Color.FromArgb(255, 247, 232);
            txtSDT.ReadOnly = true;
            txtSDT.Size = new Size(279, 27);
            txtSDT.TabIndex = 6;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmail.Location = new Point(23, 231);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(47, 20);
            lblEmail.TabIndex = 7;
            lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(23, 255);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.BackColor = Color.FromArgb(36, 20, 28);
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.ForeColor = Color.FromArgb(255, 247, 232);
            txtEmail.ReadOnly = true;
            txtEmail.Size = new Size(279, 27);
            txtEmail.TabIndex = 8;
            // 
            // lblDiemTichLuy
            // 
            lblDiemTichLuy.AutoSize = true;
            lblDiemTichLuy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDiemTichLuy.Location = new Point(23, 288);
            lblDiemTichLuy.Name = "lblDiemTichLuy";
            lblDiemTichLuy.Size = new Size(101, 20);
            lblDiemTichLuy.TabIndex = 9;
            lblDiemTichLuy.Text = "Điểm tích lũy";
            // 
            // txtDiemTichLuy
            // 
            txtDiemTichLuy.Location = new Point(23, 312);
            txtDiemTichLuy.Margin = new Padding(3, 4, 3, 4);
            txtDiemTichLuy.Name = "txtDiemTichLuy";
            txtDiemTichLuy.BackColor = Color.FromArgb(36, 20, 28);
            txtDiemTichLuy.BorderStyle = BorderStyle.FixedSingle;
            txtDiemTichLuy.ForeColor = Color.FromArgb(255, 247, 232);
            txtDiemTichLuy.ReadOnly = true;
            txtDiemTichLuy.Size = new Size(134, 27);
            txtDiemTichLuy.TabIndex = 10;
            // 
            // pnlPhanCach
            // 
            pnlPhanCach.BackColor = Color.FromArgb(130, 82, 78);
            pnlPhanCach.Location = new Point(23, 345);
            pnlPhanCach.Margin = new Padding(3, 4, 3, 4);
            pnlPhanCach.Name = "pnlPhanCach";
            pnlPhanCach.Size = new Size(279, 1);
            pnlPhanCach.TabIndex = 12;
            // 
            // lblTrangThaiTK
            // 
            lblTrangThaiTK.AutoSize = true;
            lblTrangThaiTK.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTrangThaiTK.Location = new Point(23, 351);
            lblTrangThaiTK.Name = "lblTrangThaiTK";
            lblTrangThaiTK.Size = new Size(149, 20);
            lblTrangThaiTK.TabIndex = 13;
            lblTrangThaiTK.Text = "Trạng thái tài khoản";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.logo;
            pictureBox1.Location = new Point(32, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(80, 60);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // frmKhachHang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(59, 29, 37);
            ClientSize = new Size(1262, 673);
            Controls.Add(pictureBox1);
            Controls.Add(pnlChiTiet);
            Controls.Add(pnlDanhSach);
            Controls.Add(pnlTop);
            Controls.Add(lblTieuDe);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(3, 4, 3, 4);
            AutoScroll = true;
            Name = "frmKhachHang";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý khách hàng";
            Load += frmKhachHang_Load;
            Paint += frmKhachHang_Paint;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).EndInit();
            pnlChiTiet.ResumeLayout(false);
            pnlChiTiet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTieuDe;
        private Panel pnlTop;
        private Label lblTimKiem;
        private TextBox txtTimKiemSDT;
        private Label lblLocTrangThai;
        private ComboBox cboTrangThai;
        private Button btnLamMoi;
        private Panel pnlDanhSach;
        private DataGridView dgvKhachHang;
        private DataGridViewTextBoxColumn MaKH;
        private DataGridViewTextBoxColumn HoTen;
        private DataGridViewTextBoxColumn SDT;
        private DataGridViewTextBoxColumn Email;
        private DataGridViewTextBoxColumn DiemTichLuy;
        private DataGridViewTextBoxColumn TrangThai;
        private Panel pnlChiTiet;
        private Label lblTieuDeChiTiet;
        private Label lblMaKH;
        private TextBox txtMaKH;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblSDT;
        private TextBox txtSDT;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblDiemTichLuy;
        private TextBox txtDiemTichLuy;
        private Panel pnlPhanCach;
        private Label lblTrangThaiTK;

        #endregion

        private PictureBox pictureBox1;
        private Button button1;
    }
}
