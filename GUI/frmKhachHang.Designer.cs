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
            btnCapNhatDiem = new Button();
            pnlPhanCach = new Panel();
            lblTrangThaiTK = new Label();
            btnKhoaMoTK = new Button();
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
            pnlTop.BackColor = Color.FromArgb(118, 62, 160);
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
            txtTimKiemSDT.Name = "txtTimKiemSDT";
            txtTimKiemSDT.Size = new Size(342, 31);
            txtTimKiemSDT.TabIndex = 1;
            txtTimKiemSDT.TextChanged += txtTimKiemSDT_TextChanged;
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
            btnLamMoi.BackColor = Color.FromArgb(243, 234, 40);
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.Black;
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
            pnlDanhSach.BackColor = Color.White;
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
            dataGridViewCellStyle1.BackColor = Color.FromArgb(247, 246, 250);
            dgvKhachHang.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhachHang.BackgroundColor = Color.White;
            dgvKhachHang.BorderStyle = BorderStyle.None;
            dgvKhachHang.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvKhachHang.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(52, 86, 175);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(52, 86, 175);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvKhachHang.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvKhachHang.ColumnHeadersHeight = 40;
            dgvKhachHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvKhachHang.Columns.AddRange(new DataGridViewColumn[] { MaKH, HoTen, SDT, Email, DiemTichLuy, TrangThai });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(45, 22, 68);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(118, 62, 160);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(243, 234, 40);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvKhachHang.DefaultCellStyle = dataGridViewCellStyle3;
            dgvKhachHang.Dock = DockStyle.Fill;
            dgvKhachHang.EnableHeadersVisualStyles = false;
            dgvKhachHang.GridColor = Color.FromArgb(230, 230, 238);
            dgvKhachHang.Location = new Point(16, 19);
            dgvKhachHang.Margin = new Padding(3, 4, 3, 4);
            dgvKhachHang.Name = "dgvKhachHang";
            dgvKhachHang.ReadOnly = true;
            dgvKhachHang.RowHeadersVisible = false;
            dgvKhachHang.RowHeadersWidth = 51;
            dgvKhachHang.RowTemplate.Height = 36;
            dgvKhachHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhachHang.Size = new Size(816, 401);
            dgvKhachHang.TabIndex = 0;
            dgvKhachHang.CellClick += dgvKhachHang_CellClick;
            // 
            // MaKH
            // 
            MaKH.HeaderText = "Mã KH";
            MaKH.MinimumWidth = 6;
            MaKH.Name = "MaKH";
            MaKH.ReadOnly = true;
            // 
            // HoTen
            // 
            HoTen.HeaderText = "Họ và tên";
            HoTen.MinimumWidth = 6;
            HoTen.Name = "HoTen";
            HoTen.ReadOnly = true;
            // 
            // SDT
            // 
            SDT.HeaderText = "Số điện thoại";
            SDT.MinimumWidth = 6;
            SDT.Name = "SDT";
            SDT.ReadOnly = true;
            // 
            // Email
            // 
            Email.HeaderText = "Email";
            Email.MinimumWidth = 6;
            Email.Name = "Email";
            Email.ReadOnly = true;
            // 
            // DiemTichLuy
            // 
            DiemTichLuy.HeaderText = "Điểm";
            DiemTichLuy.MinimumWidth = 6;
            DiemTichLuy.Name = "DiemTichLuy";
            DiemTichLuy.ReadOnly = true;
            // 
            // TrangThai
            // 
            TrangThai.HeaderText = "Trạng thái";
            TrangThai.MinimumWidth = 6;
            TrangThai.Name = "TrangThai";
            TrangThai.ReadOnly = true;
            // 
            // pnlChiTiet
            // 
            pnlChiTiet.BackColor = Color.White;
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
            pnlChiTiet.Controls.Add(btnCapNhatDiem);
            pnlChiTiet.Controls.Add(pnlPhanCach);
            pnlChiTiet.Controls.Add(lblTrangThaiTK);
            pnlChiTiet.Controls.Add(btnKhoaMoTK);
            pnlChiTiet.Location = new Point(908, 204);
            pnlChiTiet.Margin = new Padding(3, 4, 3, 4);
            pnlChiTiet.Name = "pnlChiTiet";
            pnlChiTiet.Size = new Size(325, 439);
            pnlChiTiet.TabIndex = 0;
            pnlChiTiet.Paint += pnlCard_Paint;
            // 
            // lblTieuDeChiTiet
            // 
            lblTieuDeChiTiet.AutoSize = true;
            lblTieuDeChiTiet.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTieuDeChiTiet.ForeColor = Color.FromArgb(45, 22, 68);
            lblTieuDeChiTiet.Location = new Point(23, 19);
            lblTieuDeChiTiet.Name = "lblTieuDeChiTiet";
            lblTieuDeChiTiet.Size = new Size(246, 28);
            lblTieuDeChiTiet.TabIndex = 0;
            lblTieuDeChiTiet.Text = "THÔNG TIN ĐIỀU CHỈNH";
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
            txtMaKH.ReadOnly = true;
            txtMaKH.Size = new Size(279, 27);
            txtMaKH.TabIndex = 2;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHoTen.Location = new Point(23, 132);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(76, 20);
            lblHoTen.TabIndex = 3;
            lblHoTen.Text = "Họ và tên";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(23, 156);
            txtHoTen.Margin = new Padding(3, 4, 3, 4);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.ReadOnly = true;
            txtHoTen.Size = new Size(279, 27);
            txtHoTen.TabIndex = 4;
            // 
            // lblSDT
            // 
            lblSDT.AutoSize = true;
            lblSDT.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSDT.Location = new Point(23, 201);
            lblSDT.Name = "lblSDT";
            lblSDT.Size = new Size(100, 20);
            lblSDT.TabIndex = 5;
            lblSDT.Text = "Số điện thoại";
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(23, 225);
            txtSDT.Margin = new Padding(3, 4, 3, 4);
            txtSDT.Name = "txtSDT";
            txtSDT.ReadOnly = true;
            txtSDT.Size = new Size(279, 27);
            txtSDT.TabIndex = 6;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmail.Location = new Point(23, 270);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(47, 20);
            lblEmail.TabIndex = 7;
            lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(23, 294);
            txtEmail.Margin = new Padding(3, 4, 3, 4);
            txtEmail.Name = "txtEmail";
            txtEmail.ReadOnly = true;
            txtEmail.Size = new Size(279, 27);
            txtEmail.TabIndex = 8;
            // 
            // lblDiemTichLuy
            // 
            lblDiemTichLuy.AutoSize = true;
            lblDiemTichLuy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDiemTichLuy.Location = new Point(23, 350);
            lblDiemTichLuy.Name = "lblDiemTichLuy";
            lblDiemTichLuy.Size = new Size(101, 20);
            lblDiemTichLuy.TabIndex = 9;
            lblDiemTichLuy.Text = "Điểm tích lũy";
            // 
            // txtDiemTichLuy
            // 
            txtDiemTichLuy.Location = new Point(23, 377);
            txtDiemTichLuy.Margin = new Padding(3, 4, 3, 4);
            txtDiemTichLuy.Name = "txtDiemTichLuy";
            txtDiemTichLuy.Size = new Size(134, 27);
            txtDiemTichLuy.TabIndex = 10;
            // 
            // btnCapNhatDiem
            // 
            btnCapNhatDiem.BackColor = Color.FromArgb(243, 234, 40);
            btnCapNhatDiem.FlatAppearance.BorderSize = 0;
            btnCapNhatDiem.FlatStyle = FlatStyle.Flat;
            btnCapNhatDiem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCapNhatDiem.ForeColor = Color.Black;
            btnCapNhatDiem.Location = new Point(163, 368);
            btnCapNhatDiem.Margin = new Padding(3, 4, 3, 4);
            btnCapNhatDiem.Name = "btnCapNhatDiem";
            btnCapNhatDiem.Size = new Size(150, 43);
            btnCapNhatDiem.TabIndex = 11;
            btnCapNhatDiem.Text = "Cập nhật điểm";
            btnCapNhatDiem.UseVisualStyleBackColor = false;
            btnCapNhatDiem.Click += btnCapNhatDiem_Click;
            // 
            // pnlPhanCach
            // 
            pnlPhanCach.BackColor = Color.FromArgb(225, 225, 233);
            pnlPhanCach.Location = new Point(23, 467);
            pnlPhanCach.Margin = new Padding(3, 4, 3, 4);
            pnlPhanCach.Name = "pnlPhanCach";
            pnlPhanCach.Size = new Size(365, 1);
            pnlPhanCach.TabIndex = 12;
            // 
            // lblTrangThaiTK
            // 
            lblTrangThaiTK.AutoSize = true;
            lblTrangThaiTK.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTrangThaiTK.Location = new Point(23, 504);
            lblTrangThaiTK.Name = "lblTrangThaiTK";
            lblTrangThaiTK.Size = new Size(149, 20);
            lblTrangThaiTK.TabIndex = 13;
            lblTrangThaiTK.Text = "Trạng thái tài khoản";
            // 
            // btnKhoaMoTK
            // 
            btnKhoaMoTK.BackColor = Color.Crimson;
            btnKhoaMoTK.FlatAppearance.BorderSize = 0;
            btnKhoaMoTK.FlatStyle = FlatStyle.Flat;
            btnKhoaMoTK.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnKhoaMoTK.ForeColor = Color.White;
            btnKhoaMoTK.Location = new Point(23, 543);
            btnKhoaMoTK.Margin = new Padding(3, 4, 3, 4);
            btnKhoaMoTK.Name = "btnKhoaMoTK";
            btnKhoaMoTK.Size = new Size(365, 51);
            btnKhoaMoTK.TabIndex = 14;
            btnKhoaMoTK.Text = "Khóa tài khoản";
            btnKhoaMoTK.UseVisualStyleBackColor = false;
            btnKhoaMoTK.Click += btnKhoaMoTK_Click;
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
            BackColor = Color.FromArgb(45, 22, 68);
            ClientSize = new Size(1262, 673);
            Controls.Add(pictureBox1);
            Controls.Add(pnlChiTiet);
            Controls.Add(pnlDanhSach);
            Controls.Add(pnlTop);
            Controls.Add(lblTieuDe);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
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
        private Button btnCapNhatDiem;
        private Panel pnlPhanCach;
        private Label lblTrangThaiTK;
        private Button btnKhoaMoTK;

        #endregion

        private PictureBox pictureBox1;
    }
}