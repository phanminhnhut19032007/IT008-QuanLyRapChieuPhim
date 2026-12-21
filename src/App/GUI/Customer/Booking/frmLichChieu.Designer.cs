#nullable disable
namespace Cinema.GUI.Forms.SqlServer;

partial class frmLichChieu
{
    private void InitializeComponent()
    {
        tlpChinh = new TableLayoutPanel();
        top = new TableLayoutPanel();
        title = new Label();
        btnBack = new Button();
        days = new TableLayoutPanel();
        filters = new TableLayoutPanel();
        lblNgayChieu = new Label();
        dtpNgayChieu = new DateTimePicker();
        lblPhim = new Label();
        cboLocPhim = new ComboBox();
        btnTaiLai = new Button();
        lblCount = new Label();
        viewport = new Panel();
        movies = new TableLayoutPanel();
        SuspendLayout();
        tlpChinh.SuspendLayout();
        top.SuspendLayout();
        days.SuspendLayout();
        filters.SuspendLayout();
        movies.SuspendLayout();

        tlpChinh.Name = "tlpChinh";
        tlpChinh.Dock = DockStyle.Fill;
        tlpChinh.Margin = new Padding(0);
        tlpChinh.ColumnCount = 1;
        tlpChinh.RowCount = 5;
        tlpChinh.BackColor = Color.FromArgb(26, 26, 78);
        tlpChinh.Padding = new Padding(20, 0, 20, 16);
        tlpChinh.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpChinh.RowStyles.Add(new RowStyle(SizeType.Absolute, 67F));
        tlpChinh.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
        tlpChinh.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        tlpChinh.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        tlpChinh.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        top.Name = "top";
        top.Dock = DockStyle.Fill;
        top.Margin = new Padding(0);
        top.ColumnCount = 2;
        top.RowCount = 1;
        tlpChinh.Controls.Add(top, 0, 0);
        top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        top.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
        top.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        title.Name = "title";
        title.Dock = DockStyle.Fill;
        title.Text = "Đặt vé   /   Chọn suất chiếu";
        title.UseMnemonic = false;
        title.AutoEllipsis = true;
        title.TextAlign = ContentAlignment.MiddleLeft;
        title.ForeColor = Color.FromArgb(246, 248, 255);
        title.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        top.Controls.Add(title, 0, 0);

        btnBack.Name = "btnBack";
        btnBack.Dock = DockStyle.Fill;
        btnBack.Text = "Quay lại";
        btnBack.FlatStyle = FlatStyle.Flat;
        btnBack.FlatAppearance.BorderSize = 0;
        btnBack.Cursor = Cursors.Hand;
        btnBack.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnBack.BackColor = Color.FromArgb(55, 65, 100);
        btnBack.ForeColor = Color.FromArgb(246, 248, 255);
        btnBack.UseVisualStyleBackColor = false;
        btnBack.Margin = new Padding(3, 14, 3, 14);
        top.Controls.Add(btnBack, 1, 0);

        days.Name = "days";
        days.Dock = DockStyle.Fill;
        days.Margin = new Padding(0);
        days.ColumnCount = 7;
        days.RowCount = 1;
        tlpChinh.Controls.Add(days, 0, 1);
        days.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 1F));
        days.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 1F));
        days.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 1F));
        days.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 1F));
        days.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 1F));
        days.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 1F));
        days.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 1F));
        days.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        filters.Name = "filters";
        filters.Dock = DockStyle.Fill;
        filters.Margin = new Padding(0);
        filters.ColumnCount = 5;
        filters.RowCount = 1;
        filters.BackColor = Color.FromArgb(44, 34, 85);
        filters.Margin = new Padding(3, 8, 3, 0);
        filters.Padding = new Padding(10, 0, 10, 0);
        tlpChinh.Controls.Add(filters, 0, 2);
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 85F));
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 146F));
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 66F));
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 116F));
        filters.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        lblNgayChieu.Name = "lblNgayChieu";
        lblNgayChieu.Dock = DockStyle.Fill;
        lblNgayChieu.Text = "Ngày khác";
        lblNgayChieu.UseMnemonic = false;
        lblNgayChieu.AutoEllipsis = true;
        lblNgayChieu.TextAlign = ContentAlignment.MiddleLeft;
        lblNgayChieu.ForeColor = Color.FromArgb(181, 194, 219);
        lblNgayChieu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        filters.Controls.Add(lblNgayChieu, 0, 0);

        dtpNgayChieu.Name = "dtpNgayChieu";
        dtpNgayChieu.Format = DateTimePickerFormat.Custom;
        dtpNgayChieu.CustomFormat = "dd/MM/yyyy";
        dtpNgayChieu.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        dtpNgayChieu.AccessibleName = "Ngày chiếu";
        filters.Controls.Add(dtpNgayChieu, 1, 0);

        lblPhim.Name = "lblPhim";
        lblPhim.Dock = DockStyle.Fill;
        lblPhim.Text = "Phim";
        lblPhim.UseMnemonic = false;
        lblPhim.AutoEllipsis = true;
        lblPhim.TextAlign = ContentAlignment.MiddleLeft;
        lblPhim.ForeColor = Color.FromArgb(181, 194, 219);
        lblPhim.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPhim.TextAlign = ContentAlignment.MiddleCenter;
        filters.Controls.Add(lblPhim, 2, 0);

        cboLocPhim.Name = "cboLocPhim";
        cboLocPhim.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLocPhim.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cboLocPhim.DisplayMember = "Name";
        cboLocPhim.ValueMember = "Id";
        cboLocPhim.AccessibleName = "Chọn phim";
        filters.Controls.Add(cboLocPhim, 3, 0);

        btnTaiLai.Name = "btnTaiLai";
        btnTaiLai.Dock = DockStyle.Fill;
        btnTaiLai.Text = "Tải lại";
        btnTaiLai.FlatStyle = FlatStyle.Flat;
        btnTaiLai.FlatAppearance.BorderSize = 0;
        btnTaiLai.Cursor = Cursors.Hand;
        btnTaiLai.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnTaiLai.BackColor = Color.FromArgb(55, 65, 100);
        btnTaiLai.ForeColor = Color.FromArgb(246, 248, 255);
        btnTaiLai.UseVisualStyleBackColor = false;
        btnTaiLai.Margin = new Padding(12, 10, 0, 10);
        filters.Controls.Add(btnTaiLai, 4, 0);

        lblCount.Name = "lblCount";
        lblCount.Dock = DockStyle.Fill;
        lblCount.Text = "Đang tải suất chiếu…";
        lblCount.UseMnemonic = false;
        lblCount.AutoEllipsis = true;
        lblCount.TextAlign = ContentAlignment.MiddleLeft;
        lblCount.ForeColor = Color.FromArgb(243, 234, 40);
        lblCount.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        tlpChinh.Controls.Add(lblCount, 0, 3);

        viewport.Name = "viewport";
        viewport.Dock = DockStyle.Fill;
        viewport.Margin = new Padding(0);
        viewport.AutoScroll = true;
        tlpChinh.Controls.Add(viewport, 0, 4);

        movies.Name = "movies";
        movies.Dock = DockStyle.Fill;
        movies.Margin = new Padding(0);
        movies.ColumnCount = 1;
        movies.RowCount = 0;
        movies.Dock = DockStyle.Top;
        movies.AutoSize = true;
        movies.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        viewport.Controls.Add(movies);
        movies.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Font = new Font("Segoe UI", 9.5F);
        ClientSize = new Size(1050, 680);
        MinimumSize = new Size(890, 570);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Đặt vé • Chọn suất chiếu";
        Controls.Add(tlpChinh);
        movies.ResumeLayout(true);
        filters.ResumeLayout(true);
        days.ResumeLayout(true);
        top.ResumeLayout(true);
        tlpChinh.ResumeLayout(true);
        btnBack.Click += Back_Click;
        btnTaiLai.Click += BtnTaiLai_Click;
        dtpNgayChieu.ValueChanged += DtpNgayChieu_ValueChanged;
        cboLocPhim.SelectedIndexChanged += CboLocPhim_SelectedIndexChanged;
        ResumeLayout(true);
    }

    private TableLayoutPanel tlpChinh;
    private TableLayoutPanel top;
    private Label title;
    private Button btnBack;
    private TableLayoutPanel days;
    private TableLayoutPanel filters;
    private Label lblNgayChieu;
    private DateTimePicker dtpNgayChieu;
    private Label lblPhim;
    private ComboBox cboLocPhim;
    private Button btnTaiLai;
    private Label lblCount;
    private Panel viewport;
    private TableLayoutPanel movies;
}
