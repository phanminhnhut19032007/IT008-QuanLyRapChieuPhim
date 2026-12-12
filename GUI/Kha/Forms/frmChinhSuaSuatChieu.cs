using Cinema.BUS.SqlServer;

namespace Cinema.GUI.Forms.SqlServer;

public sealed partial class frmChinhSuaSuatChieu : CinemaForm
{
    public frmChinhSuaSuatChieu()
    {
        InitializeComponent();
        lblThoiGianDonPhong.Text = $"{LichChieuBUS.CleanupMinutes} phút sau khi kết thúc";
    }

    protected override Control WorkSurface => tlpChinh;
    internal ComboBox Movie => cboPhim;
    internal ComboBox Room => cboPhong;
    internal DateTimePicker StartTime => dtpBatDau;
    internal Label EndTime => lblGioKetThuc;
    internal NumericUpDown Price => nudGia;
    internal Button SaveButton => btnLuu;
}
