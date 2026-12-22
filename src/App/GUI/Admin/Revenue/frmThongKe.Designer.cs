using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace QuanLyRapChieuPhim.GUI
{
    partial class frmThongKe
    {
        private IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            ChartArea chartArea1 = new ChartArea();
            Series series1 = new Series();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlTop = new Panel();
            pictureBox1 = new PictureBox();
            btnThongKe = new Button();
            cboKieuThongKe = new ComboBox();
            lblKieuThongKe = new Label();
            dtpDenNgay = new DateTimePicker();
            lblDenNgay = new Label();
            dtpTuNgay = new DateTimePicker();
            lblTuNgay = new Label();
            lblTieuDe = new Label();
            pnlTongQuan = new Panel();
            tblKpi = new TableLayoutPanel();
            pnlCardTongVe = new Panel();
            lblTongVe = new Label();
            lblTongVeTitle = new Label();
            pnlCardDoanhThu = new Panel();
            lblTongDoanhThu = new Label();
            lblTongDoanhThuTitle = new Label();
            pnlMain = new Panel();
            splitMain = new SplitContainer();
            pnlChartCard = new Panel();
            chartDoanhThu = new Chart();
            lblChartTitle = new Label();
            pnlTableCard = new Panel();
            dgvThongKe = new DataGridView();
            colThoiGian = new DataGridViewTextBoxColumn();
            colSoVeBan = new DataGridViewTextBoxColumn();
            colDoanhThu = new DataGridViewTextBoxColumn();
            lblTableTitle = new Label();
            pnlTop.SuspendLayout();
            ((ISupportInitialize)pictureBox1).BeginInit();
            pnlTongQuan.SuspendLayout();
            tblKpi.SuspendLayout();
            pnlCardTongVe.SuspendLayout();
            pnlCardDoanhThu.SuspendLayout();
            pnlMain.SuspendLayout();
            ((ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            pnlChartCard.SuspendLayout();
            ((ISupportInitialize)chartDoanhThu).BeginInit();
            pnlTableCard.SuspendLayout();
            ((ISupportInitialize)dgvThongKe).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.Transparent;
            pnlTop.Controls.Add(pictureBox1);
            pnlTop.Controls.Add(btnThongKe);
            pnlTop.Controls.Add(cboKieuThongKe);
            pnlTop.Controls.Add(lblKieuThongKe);
            pnlTop.Controls.Add(dtpDenNgay);
            pnlTop.Controls.Add(lblDenNgay);
            pnlTop.Controls.Add(dtpTuNgay);
            pnlTop.Controls.Add(lblTuNgay);
            pnlTop.Controls.Add(lblTieuDe);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1262, 90);
            pnlTop.TabIndex = 0;
            pnlTop.Paint += pnlGradient_Paint;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.logo;
            pictureBox1.Location = new Point(32, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(80, 60);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // btnThongKe
            // 
            btnThongKe.BackColor = Color.FromArgb(193, 34, 57);
            btnThongKe.FlatAppearance.BorderSize = 0;
            btnThongKe.FlatStyle = FlatStyle.Flat;
            btnThongKe.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnThongKe.ForeColor = Color.White;
            btnThongKe.Location = new Point(1044, 27);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(190, 42);
            btnThongKe.TabIndex = 7;
            btnThongKe.Text = "Xem Thống Kê";
            btnThongKe.UseVisualStyleBackColor = false;
            btnThongKe.Paint += btnThongKe_Paint;
            // 
            // cboKieuThongKe
            // 
            cboKieuThongKe.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKieuThongKe.Font = new Font("Segoe UI", 9.5F);
            cboKieuThongKe.FormattingEnabled = true;
            cboKieuThongKe.Items.AddRange(new object[] { "Theo tháng", "Theo năm" });
            cboKieuThongKe.Location = new Point(836, 35);
            cboKieuThongKe.Name = "cboKieuThongKe";
            cboKieuThongKe.Size = new Size(170, 29);
            cboKieuThongKe.TabIndex = 6;
            // 
            // lblKieuThongKe
            // 
            lblKieuThongKe.AutoSize = true;
            lblKieuThongKe.BackColor = Color.Transparent;
            lblKieuThongKe.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblKieuThongKe.ForeColor = Color.White;
            lblKieuThongKe.Location = new Point(836, 13);
            lblKieuThongKe.Name = "lblKieuThongKe";
            lblKieuThongKe.Size = new Size(106, 20);
            lblKieuThongKe.TabIndex = 5;
            lblKieuThongKe.Text = "Kiểu thống kê";
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.CalendarFont = new Font("Segoe UI", 10F);
            dtpDenNgay.Font = new Font("Segoe UI", 9.5F);
            dtpDenNgay.Format = DateTimePickerFormat.Short;
            dtpDenNgay.Location = new Point(648, 36);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(170, 29);
            dtpDenNgay.TabIndex = 4;
            // 
            // lblDenNgay
            // 
            lblDenNgay.AutoSize = true;
            lblDenNgay.BackColor = Color.Transparent;
            lblDenNgay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDenNgay.ForeColor = Color.White;
            lblDenNgay.Location = new Point(648, 13);
            lblDenNgay.Name = "lblDenNgay";
            lblDenNgay.Size = new Size(75, 20);
            lblDenNgay.TabIndex = 3;
            lblDenNgay.Text = "Đến ngày";
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.CalendarFont = new Font("Segoe UI", 10F);
            dtpTuNgay.Font = new Font("Segoe UI", 9.5F);
            dtpTuNgay.Format = DateTimePickerFormat.Short;
            dtpTuNgay.Location = new Point(460, 36);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(170, 29);
            dtpTuNgay.TabIndex = 2;
            // 
            // lblTuNgay
            // 
            lblTuNgay.AutoSize = true;
            lblTuNgay.BackColor = Color.Transparent;
            lblTuNgay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTuNgay.ForeColor = Color.White;
            lblTuNgay.Location = new Point(460, 13);
            lblTuNgay.Name = "lblTuNgay";
            lblTuNgay.Size = new Size(66, 20);
            lblTuNgay.TabIndex = 1;
            lblTuNgay.Text = "Từ ngày";
            // 
            // lblTieuDe
            // 
            lblTieuDe.BackColor = Color.Transparent;
            lblTieuDe.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.White;
            lblTieuDe.Location = new Point(128, 26);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(310, 42);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "THỐNG KÊ DOANH THU";
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlTongQuan
            // 
            pnlTongQuan.BackColor = Color.FromArgb(28, 16, 22);
            pnlTongQuan.Controls.Add(tblKpi);
            pnlTongQuan.Dock = DockStyle.Top;
            pnlTongQuan.Location = new Point(0, 90);
            pnlTongQuan.Name = "pnlTongQuan";
            pnlTongQuan.Size = new Size(1262, 110);
            pnlTongQuan.TabIndex = 1;
            // 
            // tblKpi
            // 
            tblKpi.ColumnCount = 2;
            tblKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblKpi.Controls.Add(pnlCardTongVe, 0, 0);
            tblKpi.Controls.Add(pnlCardDoanhThu, 1, 0);
            tblKpi.Dock = DockStyle.Fill;
            tblKpi.Location = new Point(0, 0);
            tblKpi.Name = "tblKpi";
            tblKpi.Padding = new Padding(18, 10, 18, 10);
            tblKpi.RowCount = 1;
            tblKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblKpi.Size = new Size(1262, 110);
            tblKpi.TabIndex = 0;
            // 
            // pnlCardTongVe
            // 
            pnlCardTongVe.BackColor = Color.FromArgb(118, 24, 42);
            pnlCardTongVe.Controls.Add(lblTongVe);
            pnlCardTongVe.Controls.Add(lblTongVeTitle);
            pnlCardTongVe.Dock = DockStyle.Fill;
            pnlCardTongVe.Location = new Point(26, 12);
            pnlCardTongVe.Margin = new Padding(8, 2, 8, 2);
            pnlCardTongVe.Name = "pnlCardTongVe";
            pnlCardTongVe.Padding = new Padding(20, 7, 18, 6);
            pnlCardTongVe.Size = new Size(597, 86);
            pnlCardTongVe.TabIndex = 0;
            pnlCardTongVe.Paint += pnlGradient_Paint;
            // 
            // lblTongVe
            // 
            lblTongVe.AutoSize = true;
            lblTongVe.BackColor = Color.Transparent;
            lblTongVe.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTongVe.ForeColor = Color.FromArgb(255, 218, 143);
            lblTongVe.Location = new Point(20, 32);
            lblTongVe.Name = "lblTongVe";
            lblTongVe.Size = new Size(40, 46);
            lblTongVe.TabIndex = 1;
            lblTongVe.Text = "0";
            // 
            // lblTongVeTitle
            // 
            lblTongVeTitle.AutoSize = true;
            lblTongVeTitle.BackColor = Color.Transparent;
            lblTongVeTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTongVeTitle.ForeColor = Color.White;
            lblTongVeTitle.Location = new Point(20, 9);
            lblTongVeTitle.Name = "lblTongVeTitle";
            lblTongVeTitle.Size = new Size(152, 23);
            lblTongVeTitle.TabIndex = 0;
            lblTongVeTitle.Text = "Tổng số vé bán ra";
            // 
            // pnlCardDoanhThu
            // 
            pnlCardDoanhThu.BackColor = Color.FromArgb(118, 24, 42);
            pnlCardDoanhThu.Controls.Add(lblTongDoanhThu);
            pnlCardDoanhThu.Controls.Add(lblTongDoanhThuTitle);
            pnlCardDoanhThu.Location = new Point(639, 12);
            pnlCardDoanhThu.Margin = new Padding(8, 2, 8, 2);
            pnlCardDoanhThu.Name = "pnlCardDoanhThu";
            pnlCardDoanhThu.Padding = new Padding(20, 7, 18, 6);
            pnlCardDoanhThu.Size = new Size(597, 86);
            pnlCardDoanhThu.TabIndex = 1;
            pnlCardDoanhThu.Paint += pnlGradient_Paint;
            // 
            // lblTongDoanhThu
            // 
            lblTongDoanhThu.AutoSize = true;
            lblTongDoanhThu.BackColor = Color.Transparent;
            lblTongDoanhThu.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTongDoanhThu.ForeColor = Color.FromArgb(255, 218, 143);
            lblTongDoanhThu.Location = new Point(20, 32);
            lblTongDoanhThu.Name = "lblTongDoanhThu";
            lblTongDoanhThu.Size = new Size(71, 46);
            lblTongDoanhThu.TabIndex = 1;
            lblTongDoanhThu.Text = "0 ₫";
            // 
            // lblTongDoanhThuTitle
            // 
            lblTongDoanhThuTitle.AutoSize = true;
            lblTongDoanhThuTitle.BackColor = Color.Transparent;
            lblTongDoanhThuTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTongDoanhThuTitle.ForeColor = Color.White;
            lblTongDoanhThuTitle.Location = new Point(20, 9);
            lblTongDoanhThuTitle.Name = "lblTongDoanhThuTitle";
            lblTongDoanhThuTitle.Size = new Size(138, 23);
            lblTongDoanhThuTitle.TabIndex = 0;
            lblTongDoanhThuTitle.Text = "Tổng doanh thu";
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(28, 16, 22);
            pnlMain.Controls.Add(splitMain);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 200);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(24, 12, 24, 24);
            pnlMain.Size = new Size(1262, 473);
            pnlMain.TabIndex = 2;
            // 
            // splitMain
            // 
            splitMain.Dock = DockStyle.Fill;
            splitMain.FixedPanel = FixedPanel.Panel2;
            splitMain.Location = new Point(24, 12);
            splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            splitMain.Panel1.Controls.Add(pnlChartCard);
            splitMain.Panel1.Margin = new Padding(0, 0, 5, 0);
            splitMain.Panel1MinSize = 460;
            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.Controls.Add(pnlTableCard);
            splitMain.Panel2MinSize = 350;
            splitMain.Size = new Size(1214, 437);
            splitMain.SplitterDistance = 816;
            splitMain.SplitterWidth = 15;
            splitMain.TabIndex = 0;
            // 
            // pnlChartCard
            // 
            pnlChartCard.BackColor = Color.FromArgb(48, 24, 32);
            pnlChartCard.Controls.Add(chartDoanhThu);
            pnlChartCard.Controls.Add(lblChartTitle);
            pnlChartCard.Dock = DockStyle.Fill;
            pnlChartCard.Location = new Point(0, 0);
            pnlChartCard.Margin = new Padding(0, 0, 8, 0);
            pnlChartCard.Name = "pnlChartCard";
            pnlChartCard.Padding = new Padding(16, 12, 16, 16);
            pnlChartCard.Size = new Size(816, 437);
            pnlChartCard.TabIndex = 0;
            pnlChartCard.Paint += pnlCard_Paint;
            // 
            // chartDoanhThu
            // 
            chartDoanhThu.BackColor = Color.FromArgb(48, 24, 32);
            chartDoanhThu.BorderlineDashStyle = ChartDashStyle.Solid;
            chartDoanhThu.BorderlineWidth = 0;
            chartDoanhThu.DataSource = null;
            chartArea1.AxisX.LabelStyle.Font = new Font("Segoe UI", 9F);
            chartArea1.AxisX.LineColor = Color.FromArgb(157, 107, 92);
            chartArea1.AxisX.LabelStyle.ForeColor = Color.FromArgb(229, 206, 197);
            chartArea1.AxisX.Interval = 1D;
            chartArea1.AxisX.MajorGrid.Enabled = false;
            chartArea1.AxisX.MajorTickMark.Enabled = false;
            chartArea1.AxisY.LabelStyle.Font = new Font("Segoe UI", 9F);
            chartArea1.AxisY.LineColor = Color.FromArgb(157, 107, 92);
            chartArea1.AxisY.LabelStyle.ForeColor = Color.FromArgb(229, 206, 197);
            chartArea1.AxisY.LabelStyle.Format = "N0";
            chartArea1.AxisY.MajorGrid.Enabled = false;
            chartArea1.AxisY.MajorTickMark.Enabled = false;
            chartArea1.BackColor = Color.FromArgb(41, 20, 28);
            chartArea1.Name = "ChartAreaDoanhThu";
            chartDoanhThu.ChartAreas.Add(chartArea1);
            chartDoanhThu.Dock = DockStyle.Fill;
            chartDoanhThu.Location = new Point(16, 46);
            chartDoanhThu.Name = "chartDoanhThu";
            series1.ChartArea = "ChartAreaDoanhThu";
            series1.ChartType = SeriesChartType.Column;
            series1.Color = Color.FromArgb(241, 128, 102);
            series1.Name = "DoanhThu";
            series1.IsXValueIndexed = true;
            series1.XValueType = ChartValueType.Int32;
            series1.YValueType = ChartValueType.Double;
            chartDoanhThu.Series.Add(series1);
            chartDoanhThu.Size = new Size(784, 375);
            chartDoanhThu.TabIndex = 1;
            chartDoanhThu.Text = "chartDoanhThu";
            // 
            // lblChartTitle
            // 
            lblChartTitle.BackColor = Color.Transparent;
            lblChartTitle.Dock = DockStyle.Top;
            lblChartTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblChartTitle.ForeColor = Color.FromArgb(255, 247, 232);
            lblChartTitle.Location = new Point(16, 12);
            lblChartTitle.Name = "lblChartTitle";
            lblChartTitle.Size = new Size(784, 34);
            lblChartTitle.TabIndex = 0;
            lblChartTitle.Text = "DOANH THU THEO THỜI GIAN";
            lblChartTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlTableCard
            // 
            pnlTableCard.BackColor = Color.FromArgb(48, 24, 32);
            pnlTableCard.Controls.Add(dgvThongKe);
            pnlTableCard.Controls.Add(lblTableTitle);
            pnlTableCard.Dock = DockStyle.Fill;
            pnlTableCard.Location = new Point(0, 0);
            pnlTableCard.Margin = new Padding(8, 0, 0, 0);
            pnlTableCard.Name = "pnlTableCard";
            pnlTableCard.Padding = new Padding(16, 12, 16, 16);
            pnlTableCard.Size = new Size(383, 437);
            pnlTableCard.TabIndex = 0;
            pnlTableCard.Paint += pnlCard_Paint;
            // 
            // dgvThongKe
            // 
            dgvThongKe.AllowUserToAddRows = false;
            dgvThongKe.AllowUserToDeleteRows = false;
            dgvThongKe.AllowUserToResizeRows = false;
            dgvThongKe.AutoGenerateColumns = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(48, 24, 32);
            dgvThongKe.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvThongKe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThongKe.BackgroundColor = Color.FromArgb(41, 20, 28);
            dgvThongKe.BorderStyle = BorderStyle.None;
            dgvThongKe.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvThongKe.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(79, 34, 44);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(79, 34, 44);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvThongKe.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvThongKe.ColumnHeadersHeight = 40;
            dgvThongKe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvThongKe.Columns.AddRange(new DataGridViewColumn[] { colThoiGian, colSoVeBan, colDoanhThu });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(41, 20, 28);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(255, 247, 232);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(130, 31, 52);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(255, 247, 232);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvThongKe.DefaultCellStyle = dataGridViewCellStyle3;
            dgvThongKe.Dock = DockStyle.Fill;
            dgvThongKe.EnableHeadersVisualStyles = false;
            dgvThongKe.GridColor = Color.FromArgb(130, 82, 78);
            dgvThongKe.Location = new Point(16, 46);
            dgvThongKe.Name = "dgvThongKe";
            dgvThongKe.ReadOnly = true;
            dgvThongKe.RowHeadersVisible = false;
            dgvThongKe.RowHeadersWidth = 51;
            dgvThongKe.RowTemplate.Height = 36;
            dgvThongKe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvThongKe.Size = new Size(351, 375);
            dgvThongKe.TabIndex = 1;
            // 
            // colThoiGian
            // 
            colThoiGian.DataPropertyName = "ThoiGian";
            colThoiGian.HeaderText = "Thời gian";
            colThoiGian.MinimumWidth = 100;
            colThoiGian.Name = "colThoiGian";
            colThoiGian.ReadOnly = true;
            // 
            // colSoVeBan
            // 
            colSoVeBan.DataPropertyName = "SoVeBan";
            colSoVeBan.HeaderText = "Số vé";
            colSoVeBan.MinimumWidth = 70;
            colSoVeBan.Name = "colSoVeBan";
            colSoVeBan.ReadOnly = true;
            // 
            // colDoanhThu
            // 
            colDoanhThu.DataPropertyName = "DoanhThu";
            colDoanhThu.HeaderText = "Doanh thu";
            colDoanhThu.MinimumWidth = 100;
            colDoanhThu.Name = "colDoanhThu";
            colDoanhThu.ReadOnly = true;
            // 
            // lblTableTitle
            // 
            lblTableTitle.BackColor = Color.Transparent;
            lblTableTitle.Dock = DockStyle.Top;
            lblTableTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTableTitle.ForeColor = Color.FromArgb(255, 247, 232);
            lblTableTitle.Location = new Point(16, 12);
            lblTableTitle.Name = "lblTableTitle";
            lblTableTitle.Size = new Size(351, 34);
            lblTableTitle.TabIndex = 0;
            lblTableTitle.Text = "CHI TIẾT DOANH THU THEO NGÀY";
            lblTableTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // frmThongKe
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(28, 16, 22);
            ClientSize = new Size(1262, 673);
            Controls.Add(pnlMain);
            Controls.Add(pnlTongQuan);
            Controls.Add(pnlTop);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 10F);
            MaximizeBox = false;
            MinimumSize = new Size(1000, 650);
            Name = "frmThongKe";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thống kê doanh thu";
            Paint += frmThongKe_Paint;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((ISupportInitialize)pictureBox1).EndInit();
            pnlTongQuan.ResumeLayout(false);
            tblKpi.ResumeLayout(false);
            pnlCardTongVe.ResumeLayout(false);
            pnlCardTongVe.PerformLayout();
            pnlCardDoanhThu.ResumeLayout(false);
            pnlCardDoanhThu.PerformLayout();
            pnlMain.ResumeLayout(false);
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            pnlChartCard.ResumeLayout(false);
            ((ISupportInitialize)chartDoanhThu).EndInit();
            pnlTableCard.ResumeLayout(false);
            ((ISupportInitialize)dgvThongKe).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Label lblTieuDe;
        private Label lblTuNgay;
        private DateTimePicker dtpTuNgay;
        private Label lblDenNgay;
        private DateTimePicker dtpDenNgay;
        private Label lblKieuThongKe;
        private ComboBox cboKieuThongKe;
        private Button btnThongKe;
        private Panel pnlTongQuan;
        private TableLayoutPanel tblKpi;
        private Panel pnlCardTongVe;
        private Label lblTongVeTitle;
        private Label lblTongVe;
        private Panel pnlCardDoanhThu;
        private Label lblTongDoanhThuTitle;
        private Label lblTongDoanhThu;
        private Panel pnlMain;
        private SplitContainer splitMain;
        private Panel pnlChartCard;
        private Label lblChartTitle;
        private Chart chartDoanhThu;
        private ChartArea chartAreaDoanhThu;
        private Series seriesDoanhThu;
        private Panel pnlTableCard;
        private Label lblTableTitle;
        private DataGridView dgvThongKe;
        private DataGridViewTextBoxColumn colThoiGian;
        private DataGridViewTextBoxColumn colSoVeBan;
        private DataGridViewTextBoxColumn colDoanhThu;
        private PictureBox pictureBox1;
    }
}
