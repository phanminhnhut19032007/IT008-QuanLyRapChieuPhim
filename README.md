# 🎬 Quản Lý Rạp Chiếu Phim

**Đồ án môn IT008**

**Trường Đại học Công nghệ Thông tin – Đại học Quốc gia TP.HCM**

**Giảng viên hướng dẫn:** Nguyễn Tấn Toàn

## Thành viên

| Họ và tên | MSSV | Mảng phụ trách chính | Màn hình (Form) đảm nhận |
|---|---|---|---|
| Phan Minh Nhựt (Nhóm trưởng) | 25521354 | Backend và CSDL: thiết kế 12 bảng SQL (chuẩn hóa 3NF), kiến trúc 3 lớp, đăng nhập và đăng ký | Toàn bộ 12 bảng SQL, DataProvider, transaction đặt vé, Form Đăng nhập/Đăng ký, Đổi mật khẩu |
| Lê Đại Lợi | 25521022 | Quản lý phim, phòng chiếu, lịch chiếu (Admin) | Form Quản lý phim, Form Lịch chiếu, Form Trang chủ người dùng |
| Hoàng Bảo Kha | 25520761 | Đặt vé, sơ đồ chọn ghế (Khách hàng) và quản lý bắp nước (Admin) | Form Đặt vé chọn ghế, Form Bắp nước |
| Nguyễn Trọng Nhân | 25521292 | Khách hàng, hồ sơ và lịch sử đặt vé, thống kê doanh thu và báo cáo | Form Hồ sơ và Lịch sử vé (`frmLichSuVe`), Form Quản lý khách hàng (`frmKhachHang`), Form Thống kê, báo cáo Word |

**Cả nhóm:** họp nhóm, ghép code, kiểm tra lỗi cuối kỳ và hoàn thiện toàn bộ phần mềm.

## Giới thiệu

Ứng dụng desktop quản lý rạp chiếu phim viết bằng **C# WinForms (.NET 10)** và **SQL Server**, tổ chức theo kiến trúc 3 lớp.

## Tính năng

### Khách hàng
- Đăng ký, đăng nhập.
- Xem phim đang chiếu và sắp chiếu, tìm kiếm theo tên, mã hoặc thể loại.
- Xem chi tiết phim và trailer.
- Chọn suất chiếu, chọn ghế (thường/VIP), mua kèm bắp nước.
- Thanh toán bằng tiền mặt hoặc QR (ghi nhận trong hệ thống, chưa kết nối cổng thanh toán).
- Nhận vé điện tử có mã QR, xem lại vé đã mua.
- Quản lý thông tin cá nhân, tích điểm (1 điểm cho mỗi 10.000đ).

### Quản trị viên
- Quản lý phim: thêm, sửa, xóa, chọn poster.
- Quản lý suất chiếu, phòng chiếu và ghế.
- Quản lý dịch vụ bắp nước.
- Quản lý khách hàng, khóa tài khoản.
- Thống kê doanh thu và số vé bán ra, có biểu đồ.

### Ràng buộc nghiệp vụ trong cơ sở dữ liệu
- Các suất chiếu cùng phòng không được trùng giờ và phải cách nhau ít nhất 15 phút.
- Một ghế không thể bán hai lần trong cùng suất chiếu.
- Không thể đổi phòng của suất chiếu đã bán vé.
- Thanh toán chạy trong một transaction, lỗi thì rollback toàn bộ.

## Công nghệ

| Thành phần | Công nghệ |
|---|---|
| Ngôn ngữ | C# |
| Giao diện | Windows Forms (.NET 10) |
| Cơ sở dữ liệu | SQL Server |
| Truy cập dữ liệu | ADO.NET (`Microsoft.Data.SqlClient`) |
| Mã QR | QRCoder |
| Trailer | Microsoft WebView2 |
| Biểu đồ | WinForms.DataVisualization |

## Cấu trúc dự án

```
├── Database/
│   ├── CinemaDB.sql              # Tạo bảng, trigger, stored procedure, index
│   ├── CinemaDB_DemoData.sql     # Dữ liệu mẫu
│   └── CinemaDB_DemoPosters.sql  # Gán poster cho phim mẫu
├── src/
│   ├── App/                      # Giao diện (GUI)
│   ├── BUS/                      # Xử lý nghiệp vụ
│   ├── DAL/                      # Truy cập dữ liệu
│   └── DTO/                      # Đối tượng truyền dữ liệu
└── QuanLyRapChieuPhim.slnx
```

## Cài đặt

### Yêu cầu
- Windows 10/11
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2026 (workload *.NET desktop development*)
- SQL Server 2016 SP1 trở lên và SQL Server Management Studio (SSMS)
- [WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/) (thường có sẵn trên Windows 11)

### 1. Tải mã nguồn
```bash
git clone https://github.com/phanminhnhut19032007/IT008-QuanLyRapChieuPhim.git
cd IT008-QuanLyRapChieuPhim
```

### 2. Tạo cơ sở dữ liệu
Mở SSMS và chạy lần lượt:

1. `Database/CinemaDB.sql`
2. `Database/CinemaDB_DemoData.sql` (tùy chọn)
3. `Database/CinemaDB_DemoPosters.sql` (tùy chọn)

Dữ liệu mẫu tạo lịch chiếu theo ngày chạy script. Nếu lịch đã hết hạn, chạy lại file `CinemaDB_DemoData.sql`.

### 3. Cấu hình kết nối
Sửa `src/App/App.config` nếu cần:

```xml
<add name="CinemaDBConnection"
     connectionString="Server=.;Database=CinemaDB;Integrated Security=True;TrustServerCertificate=True;"
     providerName="Microsoft.Data.SqlClient" />
```

Với SQL Server Express, đổi `Server=.` thành `Server=.\SQLEXPRESS`.

### 4. Chạy ứng dụng
Mở `QuanLyRapChieuPhim.slnx` bằng Visual Studio, đặt `QuanLyRapChieuPhim.GUI` làm Startup Project rồi nhấn **F5**.

Hoặc dùng dòng lệnh:
```bash
dotnet run --project src/App/QuanLyRapChieuPhim.GUI.csproj
```

## Tài khoản dùng thử

| Vai trò | Tên đăng nhập | Mật khẩu |
|---|---|---|
| Quản trị viên | `admin` | `123456` |
| Khách hàng | `khachhang1` | `123456` |
|Khách hàng | `demo_kh02` | `123456` |
|Khách hàng | `demo_kh03` | `123456` |
|Khách hàng | `demo_kh04` | `123456` |
|Khách hàng | `demo_kh05` | `12345678` |






## Hạn chế hiện tại
- Chức năng **Quên mật khẩu** ở màn hình đăng nhập đang được phát triển.
- Mật khẩu được băm bằng SHA-256 không có salt, chưa phù hợp để triển khai thực tế.
