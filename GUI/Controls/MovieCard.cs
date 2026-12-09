using Cinema.FuntionHelper;
using Cinema.Model;
using QuanLyRapChieuPhim.DAL;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Cinema.Controls
{
    public class MovieCard : Panel
    {
        public Movie movie { get; }
        private readonly bool _isUpcoming;
        private readonly ShowtimeDAL _showtimeDal = new ShowtimeDAL();

        private FlowLayoutPanel? _pnlSchedule;
        private Button? _selectedTimeBtn;

        // Sự kiện bắn ra Form cha khi người dùng bấm chọn một giờ chiếu
        public event EventHandler<Showtime>? ShowtimeSelected;

        public MovieCard(Movie m, bool isUpcoming = false)
        {
            _isUpcoming = isUpcoming;
            movie = m;
            Size = new Size(528, 350);
            BackColor = Color.Transparent;
            DoubleBuffered = true;

            PictureBox picPoster = new PictureBox
            {
                Bounds = new Rectangle(0, 0, 240, 350),
                SizeMode = PictureBoxSizeMode.StretchImage,
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };

            string imgPath = ImageHelper.ResPath(movie.pathposterfile);
            if (!string.IsNullOrEmpty(movie.pathposterfile) && File.Exists(imgPath))
            {
                try
                {
                    byte[] imgBytes = File.ReadAllBytes(imgPath);
                    using var ms = new MemoryStream(imgBytes);
                    using var rawImg = Image.FromStream(ms);
                    picPoster.Image = new Bitmap(rawImg, new Size(240, 350));
                }
                catch
                {
                    MessageBox.Show($"File ảnh bị lỗi định dạng (WebP/AVIF): {movie.pathposterfile}");
                }
            }

            int X = 252;
            int Width = 276;

            Label lblTitle = new Label
            {
                Text = movie.title,
                Bounds = new Rectangle(X, 0, Width, 34),
                ForeColor = Color.White,
                Font = new Font("Times New Roman", 15f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                Cursor = Cursors.Hand
            };

            Label lblGenre = new Label
            {
                Text = $"🏷️  {movie.genre}",
                Bounds = new Rectangle(X, 38, Width - 30, 24),
                ForeColor = Color.White,
                Font = new Font("Times New Roman", 10f),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                Cursor = Cursors.Hand
            };

            var lblMeta = new Label
            {
                Text = $"🕒  {movie.duration}'   🌐  {movie.nation}   💬  Phụ Đề",
                Bounds = new Rectangle(X, 64, Width, 24),
                ForeColor = Color.White,
                Font = new Font("Times New Roman", 10f, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };

            Label lblAgeDesc = new Label
            {
                Text = $"👤  {GetAgeDescription(movie.age)}",
                Bounds = new Rectangle(X, 90, Width, 38),
                ForeColor = Color.White,
                Font = new Font("Times New Roman", 9f, FontStyle.Regular),
                TextAlign = ContentAlignment.TopLeft
            };

            Controls.Add(picPoster);
            Controls.Add(lblTitle);
            Controls.Add(lblGenre);
            Controls.Add(lblMeta);
            Controls.Add(lblAgeDesc);

            if (!isUpcoming)
            {
                // Khung chứa lịch chiếu có thanh cuộn dọc (cao 205px để chứa thoải mái nhiều ngày & giờ)
                _pnlSchedule = new FlowLayoutPanel
                {
                    Bounds = new Rectangle(X, 138, Width, 205),
                    BackColor = Color.FromArgb(22, 28, 52),
                    FlowDirection = FlowDirection.TopDown,
                    WrapContents = false,
                    AutoScroll = true,
                    Padding = new Padding(10, 8, 10, 8),
                    BorderStyle = BorderStyle.FixedSingle
                };

                // Cho phép lăn chuột cuộn mượt ngay khi di chuột vào khung lịch chiếu
                _pnlSchedule.MouseEnter += (s, e) => _pnlSchedule.Focus();

                Controls.Add(_pnlSchedule);
                LoadSchedules();
            }
            else
            {
                string release = movie.releasedate.HasValue
                    ? $"Dự kiến khởi chiếu {movie.releasedate.Value:dd/MM/yyyy}"
                    : "Sắp khởi chiếu tại rạp";

                var lblRelease = new Label
                {
                    Text = $"📅  {release}",
                    Bounds = new Rectangle(X, 145, Width, 28),
                    ForeColor = Color.FromArgb(243, 234, 40),
                    Font = new Font("Segoe UI", 10f, FontStyle.Bold)
                };
                Controls.Add(lblRelease);
            }

            picPoster.Click += picPoster_Click;
            lblTitle.Click += picPoster_Click;
        }

        /// <summary>
        /// Tải toàn bộ lịch chiếu của phim từ SQL Server, nhóm theo từng ngày và từng phòng chiếu
        /// </summary>
        public void LoadSchedules()
        {
            if (_pnlSchedule == null) return;

            _pnlSchedule.SuspendLayout();
            _pnlSchedule.Controls.Clear();
            _selectedTimeBtn = null;

            List<Showtime> showtimes;
            try
            {
                showtimes = _showtimeDal.GetShowtimesByMovie(movie.id);
            }
            catch (Exception ex)
            {
                _pnlSchedule.Controls.Add(new Label
                {
                    Text = $"Lỗi tải suất chiếu: {ex.Message}",
                    ForeColor = Color.OrangeRed,
                    Font = new Font("Segoe UI", 8.5f),
                    AutoSize = true
                });
                _pnlSchedule.ResumeLayout();
                return;
            }

            if (showtimes.Count == 0)
            {
                _pnlSchedule.Controls.Add(new Label
                {
                    Text = "Chưa có lịch chiếu cho phim này.",
                    ForeColor = Color.LightGray,
                    Font = new Font("Segoe UI", 9f, FontStyle.Italic),
                    AutoSize = true,
                    Margin = new Padding(2, 8, 2, 4)
                });
                _pnlSchedule.ResumeLayout();
                return;
            }

            Color yellowColor = Color.FromArgb(243, 234, 40);
            Color grayBorder = Color.FromArgb(120, 130, 160);

            // Trừ 38px (20px Padding trái/phải + 18px thanh cuộn dọc) để không bị tràn thanh cuộn ngang
            int innerWidth = _pnlSchedule.Width - 38;
            bool isFirstButton = true;

            // Nhóm theo từng NGÀY CHIẾU
            foreach (var dateGroup in showtimes.GroupBy(s => s.NgayChieu.Date))
            {
                var lblDate = new Label
                {
                    Text = $"{GetVietnameseDayOfWeek(dateGroup.Key.DayOfWeek)}, {dateGroup.Key:dd/MM/yyyy}",
                    ForeColor = yellowColor,
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                    AutoSize = true,
                    Margin = new Padding(0, 4, 0, 2)
                };
                _pnlSchedule.Controls.Add(lblDate);

                // Nhóm tiếp theo PHÒNG CHIẾU / ĐỊNH DẠNG (STANDARD, IMAX...)
                foreach (var roomGroup in dateGroup.GroupBy(s => s.TenPhong))
                {
                    var lblFormat = new Label
                    {
                        Text = roomGroup.Key.ToUpper(),
                        ForeColor = Color.White,
                        Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                        AutoSize = true,
                        Margin = new Padding(0, 2, 0, 4)
                    };
                    _pnlSchedule.Controls.Add(lblFormat);

                    // Khung ngang chứa các nút giờ chiếu, tự động xuống hàng nếu nhiều suất
                    var flowTimes = new FlowLayoutPanel
                    {
                        Width = innerWidth,
                        AutoSize = true,
                        AutoSizeMode = AutoSizeMode.GrowAndShrink,
                        FlowDirection = FlowDirection.LeftToRight,
                        WrapContents = true,
                        BackColor = Color.Transparent,
                        Margin = new Padding(0, 0, 0, 6)
                    };

                    foreach (var st in roomGroup)
                    {
                        Button btnTime = new Button
                        {
                            Text = st.GioBatDau.ToString(@"hh\:mm"),
                            Size = new Size(65, 28),
                            Margin = new Padding(5, 0, 5, 5),
                            FlatStyle = FlatStyle.Flat,
                            BackColor = Color.Transparent,
                            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                            Cursor = Cursors.Hand,
                            Tag = st
                        };
                        btnTime.FlatAppearance.BorderSize = 1;

                        if (isFirstButton)
                        {
                            btnTime.ForeColor = yellowColor;
                            btnTime.FlatAppearance.BorderColor = yellowColor;
                            _selectedTimeBtn = btnTime;
                            isFirstButton = false;
                        }
                        else
                        {
                            btnTime.ForeColor = Color.White;
                            btnTime.FlatAppearance.BorderColor = grayBorder;
                        }

                        btnTime.Click += (s, e) =>
                        {
                            if (_selectedTimeBtn != null)
                            {
                                _selectedTimeBtn.ForeColor = Color.White;
                                _selectedTimeBtn.FlatAppearance.BorderColor = grayBorder;
                            }

                            btnTime.ForeColor = yellowColor;
                            btnTime.FlatAppearance.BorderColor = yellowColor;
                            _selectedTimeBtn = btnTime;

                            ShowtimeSelected?.Invoke(this, st);
                        };

                        flowTimes.Controls.Add(btnTime);
                    }

                    _pnlSchedule.Controls.Add(flowTimes);
                }

                // Đường kẻ ngăn cách mờ giữa các ngày chiếu
                _pnlSchedule.Controls.Add(new Panel
                {
                    Width = innerWidth,
                    Height = 1,
                    BackColor = Color.FromArgb(55, 65, 100),
                    Margin = new Padding(0, 2, 0, 6)
                });
            }

            _pnlSchedule.ResumeLayout();
        }

        public static string GetAgeDescription(string age)
        {
            if (age == "P") return "P: Phim dành cho mọi lứa tuổi";
            if (age == "K") return "K: Phim dành cho khán giả dưới 13 tuổi có người bảo hộ";
            if (age == "T13") return "T13 : Phim dành cho khán giả trên 13 tuổi";
            if (age == "T16") return "T16 : Phim dành cho khán giả trên 16 tuổi";
            if (age == "T18") return "T18 : Phim dành cho khán giả trên 18 tuổi";
            return "Chưa phân loại";
        }

        private static string GetVietnameseDayOfWeek(DayOfWeek day) => day switch
        {
            DayOfWeek.Monday => "Thứ Hai",
            DayOfWeek.Tuesday => "Thứ Ba",
            DayOfWeek.Wednesday => "Thứ Tư",
            DayOfWeek.Thursday => "Thứ Năm",
            DayOfWeek.Friday => "Thứ Sáu",
            DayOfWeek.Saturday => "Thứ Bảy",
            _ => "Chủ Nhật"
        };

        public void picPoster_Click(object? sender, EventArgs e)
        {
            MovieDetailForm detailform = new MovieDetailForm(movie, _isUpcoming);
            detailform.ShowDialog();
        }
    }
}