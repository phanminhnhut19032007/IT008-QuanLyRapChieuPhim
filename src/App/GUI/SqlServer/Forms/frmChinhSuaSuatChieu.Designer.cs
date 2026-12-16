#nullable disable

namespace Cinema.GUI.Forms.SqlServer;

partial class frmChinhSuaSuatChieu
{
    private void InitializeComponent()
    {
        tlpChinh = new TableLayoutPanel();
        tlpChiTiet = new TableLayoutPanel();
        lblPhim = new Label();
        cboPhim = new ComboBox();
        lblPhong = new Label();
        cboPhong = new ComboBox();
        lblBatDau = new Label();
        dtpBatDau = new DateTimePicker();
        lblKetThuc = new Label();
        lblGioKetThuc = new Label();
        lblGia = new Label();
        nudGia = new NumericUpDown();
        lblDonPhong = new Label();
        lblThoiGianDonPhong = new Label();
        flpNut = new FlowLayoutPanel();
        btnLuu = new Button();
        btnQuayLai = new Button();
        tlpChinh.SuspendLayout();
        tlpChiTiet.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudGia).BeginInit();
        flpNut.SuspendLayout();
        SuspendLayout();
        // 
        // tlpChinh
        // 
        tlpChinh.ColumnCount = 1;
        tlpChinh.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpChinh.Controls.Add(tlpChiTiet, 0, 0);
        tlpChinh.Controls.Add(flpNut, 0, 1);
        tlpChinh.Dock = DockStyle.Fill;
        tlpChinh.Location = new Point(0, 0);
        tlpChinh.Margin = new Padding(0);
        tlpChinh.Name = "tlpChinh";
        tlpChinh.Padding = new Padding(16);
        tlpChinh.RowCount = 2;
        tlpChinh.RowStyles.Add(new RowStyle(SizeType.Absolute, 270F));
        tlpChinh.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        tlpChinh.Size = new Size(540, 420);
        tlpChinh.TabIndex = 0;
        // 
        // tlpChiTiet
        // 
        tlpChiTiet.ColumnCount = 2;
        tlpChiTiet.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 154F));
        tlpChiTiet.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpChiTiet.Controls.Add(lblPhim, 0, 0);
        tlpChiTiet.Controls.Add(cboPhim, 1, 0);
        tlpChiTiet.Controls.Add(lblPhong, 0, 1);
        tlpChiTiet.Controls.Add(cboPhong, 1, 1);
        tlpChiTiet.Controls.Add(lblBatDau, 0, 2);
        tlpChiTiet.Controls.Add(dtpBatDau, 1, 2);
        tlpChiTiet.Controls.Add(lblKetThuc, 0, 3);
        tlpChiTiet.Controls.Add(lblGioKetThuc, 1, 3);
        tlpChiTiet.Controls.Add(lblGia, 0, 4);
        tlpChiTiet.Controls.Add(nudGia, 1, 4);
        tlpChiTiet.Controls.Add(lblDonPhong, 0, 5);
        tlpChiTiet.Controls.Add(lblThoiGianDonPhong, 1, 5);
        tlpChiTiet.Dock = DockStyle.Fill;
        tlpChiTiet.Location = new Point(16, 16);
        tlpChiTiet.Margin = new Padding(0);
        tlpChiTiet.Name = "tlpChiTiet";
        tlpChiTiet.RowCount = 6;
        tlpChiTiet.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
        tlpChiTiet.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
        tlpChiTiet.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
        tlpChiTiet.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
        tlpChiTiet.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
        tlpChiTiet.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
        tlpChiTiet.Size = new Size(508, 270);
        tlpChiTiet.TabIndex = 0;
        // 
        // lblPhim
        // 
        lblPhim.AutoEllipsis = true;
        lblPhim.Dock = DockStyle.Fill;
        lblPhim.Location = new Point(4, 0);
        lblPhim.Margin = new Padding(4, 0, 4, 0);
        lblPhim.Name = "lblPhim";
        lblPhim.Size = new Size(146, 43);
        lblPhim.TabIndex = 0;
        lblPhim.Text = "Phim";
        lblPhim.TextAlign = ContentAlignment.MiddleLeft;
        lblPhim.UseMnemonic = false;
        // 
        // cboPhim
        // 
        cboPhim.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cboPhim.BackColor = SystemColors.Window;
        cboPhim.DisplayMember = "Name";
        cboPhim.DropDownStyle = ComboBoxStyle.DropDownList;
        cboPhim.ForeColor = SystemColors.WindowText;
        cboPhim.Location = new Point(157, 7);
        cboPhim.Name = "cboPhim";
        cboPhim.Size = new Size(348, 31);
        cboPhim.TabIndex = 1;
        cboPhim.ValueMember = "Id";
        // 
        // lblPhong
        // 
        lblPhong.AutoEllipsis = true;
        lblPhong.Dock = DockStyle.Fill;
        lblPhong.Location = new Point(4, 43);
        lblPhong.Margin = new Padding(4, 0, 4, 0);
        lblPhong.Name = "lblPhong";
        lblPhong.Size = new Size(146, 43);
        lblPhong.TabIndex = 2;
        lblPhong.Text = "Phòng";
        lblPhong.TextAlign = ContentAlignment.MiddleLeft;
        lblPhong.UseMnemonic = false;
        // 
        // cboPhong
        // 
        cboPhong.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cboPhong.BackColor = SystemColors.Window;
        cboPhong.DisplayMember = "Name";
        cboPhong.DropDownStyle = ComboBoxStyle.DropDownList;
        cboPhong.ForeColor = SystemColors.WindowText;
        cboPhong.Location = new Point(157, 50);
        cboPhong.Name = "cboPhong";
        cboPhong.Size = new Size(348, 31);
        cboPhong.TabIndex = 3;
        cboPhong.ValueMember = "Id";
        // 
        // lblBatDau
        // 
        lblBatDau.AutoEllipsis = true;
        lblBatDau.Dock = DockStyle.Fill;
        lblBatDau.Location = new Point(4, 86);
        lblBatDau.Margin = new Padding(4, 0, 4, 0);
        lblBatDau.Name = "lblBatDau";
        lblBatDau.Size = new Size(146, 43);
        lblBatDau.TabIndex = 4;
        lblBatDau.Text = "Bắt đầu";
        lblBatDau.TextAlign = ContentAlignment.MiddleLeft;
        lblBatDau.UseMnemonic = false;
        // 
        // dtpBatDau
        // 
        dtpBatDau.AccessibleName = "Ngày giờ bắt đầu";
        dtpBatDau.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        dtpBatDau.CustomFormat = "dd/MM/yyyy HH:mm";
        dtpBatDau.Format = DateTimePickerFormat.Custom;
        dtpBatDau.Location = new Point(157, 92);
        dtpBatDau.MinimumSize = new Size(220, 0);
        dtpBatDau.Name = "dtpBatDau";
        dtpBatDau.Size = new Size(348, 30);
        dtpBatDau.TabIndex = 5;
        // 
        // lblKetThuc
        // 
        lblKetThuc.AutoEllipsis = true;
        lblKetThuc.Dock = DockStyle.Fill;
        lblKetThuc.Location = new Point(4, 129);
        lblKetThuc.Margin = new Padding(4, 0, 4, 0);
        lblKetThuc.Name = "lblKetThuc";
        lblKetThuc.Size = new Size(146, 43);
        lblKetThuc.TabIndex = 6;
        lblKetThuc.Text = "Kết thúc dự kiến";
        lblKetThuc.TextAlign = ContentAlignment.MiddleLeft;
        lblKetThuc.UseMnemonic = false;
        // 
        // lblGioKetThuc
        // 
        lblGioKetThuc.AutoEllipsis = true;
        lblGioKetThuc.Dock = DockStyle.Fill;
        lblGioKetThuc.Location = new Point(158, 129);
        lblGioKetThuc.Margin = new Padding(4, 0, 4, 0);
        lblGioKetThuc.Name = "lblGioKetThuc";
        lblGioKetThuc.Size = new Size(346, 43);
        lblGioKetThuc.TabIndex = 7;
        lblGioKetThuc.Text = "—";
        lblGioKetThuc.TextAlign = ContentAlignment.MiddleLeft;
        lblGioKetThuc.UseMnemonic = false;
        // 
        // lblGia
        // 
        lblGia.AutoEllipsis = true;
        lblGia.Dock = DockStyle.Fill;
        lblGia.Location = new Point(4, 172);
        lblGia.Margin = new Padding(4, 0, 4, 0);
        lblGia.Name = "lblGia";
        lblGia.Size = new Size(146, 43);
        lblGia.TabIndex = 8;
        lblGia.Text = "Giá cơ bản (VND)";
        lblGia.TextAlign = ContentAlignment.MiddleLeft;
        lblGia.UseMnemonic = false;
        // 
        // nudGia
        // 
        nudGia.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        nudGia.BackColor = SystemColors.Window;
        nudGia.DecimalPlaces = 2;
        nudGia.ForeColor = SystemColors.WindowText;
        nudGia.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
        nudGia.Location = new Point(157, 178);
        nudGia.Maximum = new decimal(new int[] { -1486618625, 232830643, 0, 131072 });
        nudGia.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
        nudGia.Name = "nudGia";
        nudGia.Size = new Size(348, 30);
        nudGia.TabIndex = 9;
        nudGia.ThousandsSeparator = true;
        nudGia.Value = new decimal(new int[] { 70000, 0, 0, 0 });
        // 
        // lblDonPhong
        // 
        lblDonPhong.AutoEllipsis = true;
        lblDonPhong.Dock = DockStyle.Fill;
        lblDonPhong.Location = new Point(4, 215);
        lblDonPhong.Margin = new Padding(4, 0, 4, 0);
        lblDonPhong.Name = "lblDonPhong";
        lblDonPhong.Size = new Size(146, 55);
        lblDonPhong.TabIndex = 10;
        lblDonPhong.Text = "Dọn phòng";
        lblDonPhong.TextAlign = ContentAlignment.MiddleLeft;
        lblDonPhong.UseMnemonic = false;
        // 
        // lblThoiGianDonPhong
        // 
        lblThoiGianDonPhong.AutoEllipsis = true;
        lblThoiGianDonPhong.Dock = DockStyle.Fill;
        lblThoiGianDonPhong.Location = new Point(158, 215);
        lblThoiGianDonPhong.Margin = new Padding(4, 0, 4, 0);
        lblThoiGianDonPhong.Name = "lblThoiGianDonPhong";
        lblThoiGianDonPhong.Size = new Size(346, 55);
        lblThoiGianDonPhong.TabIndex = 11;
        lblThoiGianDonPhong.Text = "15 phút sau khi kết thúc";
        lblThoiGianDonPhong.TextAlign = ContentAlignment.MiddleLeft;
        lblThoiGianDonPhong.UseMnemonic = false;
        // 
        // flpNut
        // 
        flpNut.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpNut.Controls.Add(btnLuu);
        flpNut.Controls.Add(btnQuayLai);
        flpNut.Dock = DockStyle.Fill;
        flpNut.Location = new Point(19, 289);
        flpNut.Name = "flpNut";
        flpNut.Size = new Size(502, 112);
        flpNut.TabIndex = 1;
        // 
        // btnLuu
        // 
        btnLuu.AutoSize = true;
        btnLuu.BackColor = Color.FromArgb(255, 190, 89);
        btnLuu.FlatAppearance.BorderColor = Color.FromArgb(255, 190, 89);
        btnLuu.FlatStyle = FlatStyle.Flat;
        btnLuu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnLuu.ForeColor = Color.FromArgb(42, 27, 8);
        btnLuu.Location = new Point(3, 3);
        btnLuu.Name = "btnLuu";
        btnLuu.Padding = new Padding(6, 2, 6, 2);
        btnLuu.Size = new Size(75, 39);
        btnLuu.TabIndex = 0;
        btnLuu.Text = "Lưu";
        btnLuu.UseVisualStyleBackColor = false;
        // 
        // btnQuayLai
        // 
        btnQuayLai.AutoSize = true;
        btnQuayLai.BackColor = Color.FromArgb(38, 49, 71);
        btnQuayLai.DialogResult = DialogResult.Cancel;
        btnQuayLai.FlatAppearance.BorderColor = Color.FromArgb(38, 49, 71);
        btnQuayLai.FlatStyle = FlatStyle.Flat;
        btnQuayLai.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnQuayLai.ForeColor = Color.FromArgb(241, 244, 250);
        btnQuayLai.Location = new Point(84, 3);
        btnQuayLai.Name = "btnQuayLai";
        btnQuayLai.Padding = new Padding(6, 2, 6, 2);
        btnQuayLai.Size = new Size(99, 39);
        btnQuayLai.TabIndex = 1;
        btnQuayLai.Text = "Quay lại";
        btnQuayLai.UseVisualStyleBackColor = false;
        // 
        // frmChinhSuaSuatChieu
        // 
        AcceptButton = btnLuu;
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(17, 21, 32);
        CancelButton = btnQuayLai;
        ClientSize = new Size(540, 420);
        Controls.Add(tlpChinh);
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(241, 244, 250);
        MinimumSize = new Size(510, 410);
        Name = "frmChinhSuaSuatChieu";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Sửa suất chiếu";
        tlpChinh.ResumeLayout(false);
        tlpChiTiet.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)nudGia).EndInit();
        flpNut.ResumeLayout(false);
        flpNut.PerformLayout();
        ResumeLayout(false);
    }

    private TableLayoutPanel tlpChinh;
    private TableLayoutPanel tlpChiTiet;
    private ComboBox cboPhim;
    private ComboBox cboPhong;
    private DateTimePicker dtpBatDau;
    private NumericUpDown nudGia;
    private Label lblGioKetThuc;
    private Label lblThoiGianDonPhong;
    private Label lblPhim;
    private Label lblPhong;
    private Label lblBatDau;
    private Label lblKetThuc;
    private Label lblGia;
    private Label lblDonPhong;
    private Button btnLuu;
    private Button btnQuayLai;
    private FlowLayoutPanel flpNut;
}
