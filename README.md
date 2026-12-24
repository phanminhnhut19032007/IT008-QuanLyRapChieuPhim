# QUẢN LÝ RẠP CHIẾU PHIM

**Trường Đại học Công nghệ Thông tin – ĐHQG-HCM (UIT)**

| Thông tin đồ án | Nội dung |
|---|---|
| Môn học | Lập trình trực quan |
| Lớp | IT008.R12 |
| Nhóm | 7 |
| Giảng viên | Nguyễn Tấn Toàn |

## Mục lục

- [Giới thiệu](#giới-thiệu) · [Mục tiêu](#mục-tiêu) · [Thành viên và phân công](#thành-viên-và-phân-công)
- [Chức năng hệ thống](#chức-năng-hệ-thống) · [Điểm nổi bật](#điểm-nổi-bật)
- [Công nghệ](#công-nghệ) · [Kiến trúc](#kiến-trúc) · [Cấu trúc thư mục](#cấu-trúc-thư-mục) · [Cơ sở dữ liệu](#cơ-sở-dữ-liệu)
- [Yêu cầu môi trường](#yêu-cầu-môi-trường) · [Cài đặt và chạy](#cài-đặt-và-chạy) · [Tài khoản demo](#tài-khoản-demo)
- [Hạn chế và hướng phát triển](#hạn-chế-và-hướng-phát-triển)

## Giới thiệu

Việc vận hành rạp chiếu phim đòi hỏi lịch chiếu, tình trạng phòng, số ghế còn trống và doanh thu phải nhất quán. Đồ án xây dựng ứng dụng Windows dùng chung dữ liệu giữa hai nhóm người dùng. Quản trị viên tổ chức hoạt động của rạp và theo dõi kết quả kinh doanh. Khách hàng tra cứu phim, đặt vé, mua thêm dịch vụ và xem lại giao dịch trên cùng ứng dụng.

## Mục tiêu

- Quản lý tập trung phim, phòng chiếu, lịch chiếu, dịch vụ và khách hàng.
- Đơn giản hóa quy trình đặt vé và giảm sai sót khi xếp lịch, bán ghế và tính tiền.
- Thiết kế giao diện trực quan để người dùng nhận biết trạng thái ghế và kiểm tra đơn trước khi xác nhận.
- Vận dụng lập trình hướng sự kiện, đồ họa và truy cập dữ liệu vào bài toán quản lý thực tế.

## Thành viên và phân công

| MSSV | Họ và tên | Phạm vi công việc |
|---|---|---|
| 25521354 | Phan Minh Nhựt (nhóm trưởng) | Kiến trúc phân lớp, thiết kế CSDL, truy cập dữ liệu, giao dịch đặt vé, đăng ký, đăng nhập và đổi mật khẩu. |
| 25521022 | Lê Đại Lợi | Quản lý phim, phòng chiếu và lịch chiếu phía quản trị và trang chủ khách hàng. |
| 25520761 | Hoàng Bảo Kha | Đặt vé và vé điện tử, quản lý ghế, sơ đồ ghế cho cả quản trị viên và khách hàng, quản lý và lựa chọn bắp nước. |
| 25521292 | Nguyễn Trọng Nhân | Quản lý khách hàng, hồ sơ cá nhân, lịch sử đặt vé, thống kê doanh thu và báo cáo Word của nhóm. |

Cả nhóm cùng tích hợp các chức năng, kiểm thử và hoàn thiện sản phẩm.

## Chức năng hệ thống

### Quản trị viên

| Phân hệ | Thao tác chính |
|---|---|
| Phim | Tìm, lọc, thêm, sửa và xóa phim theo điều kiện dữ liệu. Quản lý thể loại, poster, trailer, thời lượng, ngày khởi chiếu và trạng thái. |
| Phòng chiếu và ghế | Thêm và cập nhật phòng, thay đổi trạng thái hoạt động, tạo sơ đồ theo hàng và cột, đặt loại ghế và phụ thu. |
| Lịch chiếu | Tra cứu theo ngày và phim, chọn phòng, đặt giờ và giá cơ bản, sửa hoặc hủy suất chưa bắt đầu và chưa bán vé. |
| Bắp nước | Tìm, lọc, thêm, sửa và xóa món theo điều kiện sử dụng. Quản lý ảnh, mô tả, loại món, giá và trạng thái bán. |
| Khách hàng | Tra cứu hồ sơ, lọc theo trạng thái, khóa hoặc mở khóa tài khoản và xem lịch sử đặt vé. |
| Doanh thu | Theo dõi tiền bán hàng và số vé theo kỳ qua biểu đồ và bảng chi tiết. |

### Khách hàng

| Nhu cầu | Thao tác chính |
|---|---|
| Tài khoản | Đăng ký, đăng nhập, cập nhật hồ sơ, thay ảnh đại diện và đổi mật khẩu. |
| Tra cứu phim | Tìm phim đang chiếu hoặc sắp chiếu, xem thông tin và trailer, chọn ngày và giờ chiếu. |
| Đặt vé | Chọn ghế trên sơ đồ, thêm bắp nước hoặc combo, điều chỉnh số lượng và kiểm tra tổng tiền trước khi xác nhận. |
| Thành viên | Xem hạng và số dư điểm, dùng điểm giảm giá và tích điểm từ đơn hàng. |
| Lịch sử | Tìm, lọc và sắp xếp đơn, xem chi tiết hóa đơn, mở lại vé điện tử và lưu ảnh PNG. |

## Điểm nổi bật

- **Sơ đồ ghế tùy chỉnh.** Quản trị viên bố trí ghế thường, VIP, ghế đôi, lối đi và ghế hỏng. Khi đặt vé, khách chọn cả cặp ghế đôi và thấy trạng thái ghế theo từng suất.
- **Kiểm tra lịch chiếu.** Hệ thống xét ngày khởi chiếu, thời lượng phim và khoảng thời gian sử dụng phòng để phát hiện lịch chồng lấn.
- **Đối chiếu đơn lúc xác nhận.** Hệ thống kiểm tra lại suất, ghế, giá và dịch vụ trước khi ghi nhận. Mỗi hóa đơn có một mã QR nhận diện đơn, kể cả khi đặt nhiều ghế.
- **Điểm thành viên.** Mỗi 10.000 đồng thực trả được tính một điểm. Khi đổi điểm, một điểm tương ứng 100 đồng giảm giá.

## Công nghệ

| Công nghệ hoặc gói NuGet | Phiên bản | Vai trò |
|---|---|---|
| C# và .NET | .NET 10 | Ngôn ngữ và nền tảng chạy ứng dụng. |
| Windows Forms và System.Drawing | `net10.0-windows` | Giao diện, vẽ sơ đồ ghế và tạo ảnh vé. |
| SQL Server / Azure SQL Database | SQL Server 2017+ khi cài cục bộ | Lưu dữ liệu, thực thi T-SQL và quản lý giao dịch. |
| Microsoft.Data.SqlClient | 8.0.0 | Kết nối và thực thi lệnh SQL trong DAL. |
| System.Configuration.ConfigurationManager | 11.0.1 | Đọc cấu hình kết nối. |
| Microsoft.Web.WebView2 | 1.0.4402.50 | Hiển thị trailer trong ứng dụng. |
| QRCoder | 1.9.0 | Tạo mã QR trên vé. |
| WinForms.DataVisualization | 1.10.2 | Vẽ biểu đồ thống kê. |
| System.Data.SqlClient | 4.9.1 | Tham chiếu bổ sung trong project DAL. |
| Microsoft.Bcl.Cryptography và System.Security.Cryptography.Pkcs | 10.0.16 | Các gói hỗ trợ mật mã được khai báo trong DAL. |

## Kiến trúc

Solution gồm bốn project. Các mũi tên liền thể hiện chiều gọi từ giao diện đến dữ liệu. Các đường nét đứt thể hiện những lớp cùng tham chiếu DTO.

```mermaid
flowchart LR
    GUI["GUI · Windows Forms"] --> BUS["BUS · Nghiệp vụ"]
    BUS --> DAL["DAL · Truy cập dữ liệu"]
    DAL --> DB[("CinemaDB")]
    GUI -.-> DTO["DTO · Đối tượng truyền dữ liệu"]
    BUS -.-> DTO
    DAL -.-> DTO
```

GUI nhận thao tác và hiển thị kết quả. BUS kiểm tra quy tắc nghiệp vụ và tính toán. DAL đọc, ghi dữ liệu bằng truy vấn hoặc thủ tục lưu trữ. SQL Server thực thi ràng buộc và bảo vệ tính toàn vẹn khi nhiều thao tác cùng tác động lên dữ liệu.

## Cấu trúc thư mục

```text
QuanLyRapChieuPhim.slnx          Solution của ứng dụng
Database/
├── 01_CreateDatabase.sql       Khởi tạo cơ sở dữ liệu
└── 02_DemoData.sql             Dữ liệu phục vụ trình diễn
src/
├── App/
│   ├── Program.cs              Điểm khởi chạy
│   ├── App.config              Cấu hình kết nối
│   ├── GUI/                    Authentication, Admin, Customer, Shared
│   └── Images/                 Ảnh đăng nhập, thương hiệu, poster và bắp nước
├── BUS/                        Xử lý nghiệp vụ
├── DAL/                        Truy cập SQL Server
└── DTO/                        Mô hình dữ liệu trao đổi giữa các lớp
```

## Cơ sở dữ liệu

**CinemaDB** gồm 12 bảng. Từ một hóa đơn có thể truy ngược từng vé đến ghế, suất, phòng và phim, đồng thời tra cứu các món đã mua.

| Nhóm bảng | Quan hệ và dữ liệu chính |
|---|---|
| `TaiKhoan`, `KhachHang` | Tài khoản lưu quyền và trạng thái. Hồ sơ khách hàng liên kết qua tên đăng nhập và lưu điểm tích lũy. |
| `Phim`, `TheLoai`, `Phim_TheLoai` | Bảng trung gian biểu diễn quan hệ nhiều–nhiều giữa phim và thể loại. |
| `PhongChieu`, `Ghe`, `LichChieu` | Mỗi phòng có sơ đồ riêng. Mỗi suất gắn một phim với một phòng và khoảng thời gian chiếu. |
| `HoaDon`, `Ve` | Hóa đơn ghi tổng tiền và giảm giá. Mỗi vé liên kết hóa đơn với một ghế trong một suất. |
| `DichVu`, `ChiTietDichVu` | Danh mục món và các dòng dịch vụ theo hóa đơn, gồm số lượng và đơn giá lúc mua. |

- `usp_KiemTraTrungLichChieu` và trigger `trg_ChongTrungLichChieu` kiểm tra xung đột lịch trong cùng phòng.
- `usp_LayDanhSachGheTheoSuatChieu` cung cấp dữ liệu ghế. Trigger `trg_KiemTraGheThuocPhong` kiểm tra ghế có thuộc phòng của suất. Khóa duy nhất trên `(MaLichChieu, MaGhe)` ngăn hai vé trùng ghế trong cùng suất.
- `usp_ThanhToanDatVe` ghi hóa đơn, vé và chi tiết dịch vụ trong một giao dịch. Trigger `trg_DiemHoaDon` xử lý điểm thành viên. Nếu giao dịch gặp lỗi, các thay đổi trong giao dịch được hoàn tác.

**Lưu trữ ảnh.** Poster mẫu nằm trong `src/App/Images/Posters/`. Với ảnh tải lên mới, ứng dụng lưu đường dẫn trong CSDL. Thư mục gốc ưu tiên biến môi trường `CINESTAR_IMAGE_ROOT` (đường dẫn tuyệt đối), sau đó là `src/App/Images/Uploads/` khi chạy từ project hoặc `%LOCALAPPDATA%\Cinestar\Images\` khi chạy ngoài project. Khi chuyển máy, cần sao chép cả thư mục ảnh và giữ cấu trúc bên trong.

## Yêu cầu môi trường

| Trường hợp | Yêu cầu |
|---|---|
| Phát triển từ mã nguồn | Windows 10/11, .NET 10 SDK và quyền tải các gói NuGet khi khôi phục lần đầu. Có thể dùng dòng lệnh hoặc Visual Studio 2026 với workload **.NET desktop development**. |
| Chạy bản đã publish | Windows và .NET Desktop Runtime 10 nếu bản phát hành phụ thuộc runtime. Bản tự chứa đã kèm runtime. |
| Cơ sở dữ liệu | SQL Server 2017 trở lên hoặc Azure SQL Database. Truy vấn sử dụng `STRING_AGG` và `OPENJSON`, cần mức tương thích CSDL từ 130. Có thể dùng SSMS để chạy script. |
| Xem trailer | Microsoft Edge WebView2 Runtime và kết nối Internet. |

## Cài đặt và chạy

### Bước 1. Tải mã nguồn

Mở PowerShell trên máy có Git và chạy các lệnh sau. Nếu tải ZIP từ GitHub, giải nén rồi mở PowerShell tại thư mục chứa solution.

```powershell
git clone https://github.com/phanminhnhut19032007/IT008-QuanLyRapChieuPhim.git
cd IT008-QuanLyRapChieuPhim
```

### Bước 2. Chuẩn bị CinemaDB

Chọn một trong hai môi trường và mở cửa sổ truy vấn riêng, không có giao dịch đang mở.

- **SQL Server cục bộ.** Kết nối đến instance bằng SSMS. Script 01 tạo `CinemaDB` nếu chưa có và tài khoản có quyền tạo database. Nếu thiếu quyền này, nhờ quản trị viên tạo sẵn `CinemaDB` trống và cấp quyền tạo các đối tượng.
- **Azure SQL Database.** Tạo trước database trống tên `CinemaDB`, cho phép máy khách kết nối và mở truy vấn trực tiếp tại database này.

Chạy toàn bộ từng file theo thứ tự và kiểm tra kết quả trước khi chuyển bước.

1. [01_CreateDatabase.sql](Database/01_CreateDatabase.sql) tạo bảng, chỉ mục, kiểu bảng, thủ tục, trigger và tài khoản ban đầu. Script dừng nếu CSDL đã có bảng người dùng. Với CSDL hiện hữu, hãy đối chiếu lược đồ trước khi nâng cấp.
2. [02_DemoData.sql](Database/02_DemoData.sql) bổ sung dữ liệu mẫu và lịch cho ngày mai, ngày kia theo giờ Việt Nam. Có thể chạy lại trên CSDL demo để bổ sung suất. Script đồng bộ lại một số thông tin phim, trailer và thể loại mẫu. Poster đã đi kèm mã nguồn.

### Bước 3. Cấu hình kết nối

Trong `src/App/App.config`, thay mục `CinemaDBConnection` bên trong `<connectionStrings>` bằng **một** trong hai mẫu dưới đây. Thay các giá trị trong ngoặc nhọn bằng thông tin của môi trường đang dùng.

**SQL Server cục bộ với Windows Authentication** — dùng tên máy chủ như trong SSMS, ví dụ `.` hoặc `.\SQLEXPRESS`.

```xml
<add name="CinemaDBConnection"
     connectionString="Server={SERVER};Database={DATABASE};Integrated Security=True;TrustServerCertificate=True;"
     providerName="Microsoft.Data.SqlClient" />
```

**Azure SQL Database với SQL Authentication** — dùng tên máy chủ đầy đủ và đặt `{DATABASE}` là `CinemaDB` cho cả hai mẫu.

```xml
<add name="CinemaDBConnection"
     connectionString="Server=tcp:{SERVER},1433;Database={DATABASE};User ID={USERNAME};Password={PASSWORD};Encrypt=True;TrustServerCertificate=False;"
     providerName="Microsoft.Data.SqlClient" />
```

Giữ thông tin đăng nhập riêng trên máy. Kiểm tra thay đổi của `App.config` trước khi chia sẻ mã nguồn để tránh đưa mật khẩu lên Git.

### Bước 4. Mở solution

Mở [QuanLyRapChieuPhim.slnx](QuanLyRapChieuPhim.slnx) trong Visual Studio. Trong **Solution Explorer**, nhấp phải vào `QuanLyRapChieuPhim.GUI` và chọn **Set as Startup Project**.

### Bước 5. Biên dịch và chạy

Trong Visual Studio, chọn **Build Solution** rồi nhấn **F5**. Nếu dùng PowerShell, chạy từ thư mục gốc của repository.

```powershell
dotnet restore QuanLyRapChieuPhim.slnx
dotnet build QuanLyRapChieuPhim.slnx -c Release --no-restore
dotnet run --project src/App/QuanLyRapChieuPhim.GUI.csproj -c Release --no-build
```

### Bước 6. Đăng nhập và trải nghiệm

Dùng [tài khoản demo](#tài-khoản-demo) hoặc đăng ký tài khoản khách hàng. Sau khi chạy script 02, vào **Đặt vé → Ngày mai**, chọn suất, ghế và món tùy chọn. Kiểm tra tổng tiền trước khi xác nhận. Mở **Lịch sử đặt vé** để xem lại đơn và lưu vé.

Xác nhận đơn sẽ ghi dữ liệu vào CSDL đang kết nối, làm thay đổi tình trạng ghế, điểm và doanh thu. Hãy dùng CSDL thử nghiệm để trình diễn.

## Tài khoản demo

Các tài khoản dưới đây dùng để đăng nhập ứng dụng trên CSDL mẫu mới. Script 02 giữ mật khẩu của tài khoản đã tồn tại.

| Vai trò | Tên đăng nhập | Mật khẩu mẫu | Script tạo |
|---|---|---|---|
| Quản trị viên | `admin` | `123456` | 01 |
| Khách hàng | `khachhang1` | `123456` | 01 |
| Khách hàng | `demo_kh02`, `demo_kh03`, `demo_kh04`, `demo_kh05` | `123456` | 02 |

## Hạn chế và hướng phát triển

| Giới hạn hiện tại | Hướng phát triển đề xuất |
|---|---|
| Luồng đặt vé ghi nhận thanh toán tiền mặt. QR trên vé nhận diện hóa đơn. | Tích hợp cổng thanh toán và xây dựng chức năng kiểm soát lượt vào rạp riêng. |
| Chưa có quy trình tự khôi phục mật khẩu. Mật khẩu đang được băm bằng SHA-256 không có salt. | Bổ sung xác minh khi đặt lại mật khẩu và chuyển sang cơ chế băm mật khẩu có salt riêng cho từng tài khoản. |
| Ảnh tải lên phụ thuộc vào thư mục lưu trữ mà máy khách truy cập được. | Tổ chức kho ảnh dùng chung khi triển khai trên nhiều máy. |
