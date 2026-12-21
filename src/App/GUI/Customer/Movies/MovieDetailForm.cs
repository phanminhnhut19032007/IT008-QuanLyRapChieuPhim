using Cinema.Controls;
using Cinema.FuntionHelper;
using Cinema.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Cinema
{
    public class MovieDetailForm : Cinema.GUI.Forms.SqlServer.CinemaForm
    {
        public readonly Movie _movie;
        public readonly bool _isUpcoming;
        private DateTime _selectedDate = DateTime.Today;
        private readonly Header _header = new Header();
        public Header NavigationHeader => _header;

        private readonly BufferedPanel _pnlScroll = new BufferedPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Color.FromArgb(17, 23, 42)
        };

        private readonly DoubleBufferedFlowPanel _flowPage = new DoubleBufferedFlowPanel
        {
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.FromArgb(17, 23, 42),
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };

        private readonly DoubleBufferedFlowPanel _flowDates = new DoubleBufferedFlowPanel
        {
            Width = 1080,
            Height = 85,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 15, 0, 20)
        };

        private readonly DoubleBufferedFlowPanel _flowTheaters = new DoubleBufferedFlowPanel
        {
            Width = 1080,
            MinimumSize = new Size(1080, 0),
            MaximumSize = new Size(1080, 0),
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 0, 50)
        };

        // Sự kiện bắn ra khi chọn 1 suất chiếu cụ thể (Phim, Tên rạp, Ngày, Giờ)
        public event Action<Movie, string, DateTime, string>? BookingRequested;

        public MovieDetailForm(Movie movie, bool isUpcoming = false)
        {
            _movie = movie;
            _isUpcoming = isUpcoming;

           
            Text = $"{_movie.title} - Chi tiết phim";
            Size = new Size(1280, 720);
            MinimumSize = new Size(900, 560);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(17, 23, 42);
            DoubleBuffered = true;

            SuspendLayout();
            Padding = Padding.Empty;
            _header.Margin = Padding.Empty;
            _flowPage.Controls.Add(_header);
            _pnlScroll.Controls.Add(_flowPage);
            Controls.Add(_pnlScroll);
            


            BuildBackBar();
            BuildHeroSection();


            _pnlScroll.Resize += (s, e) => CenterContent();
            CenterContent();

            ResumeLayout(true);
            this.ActiveControl = _pnlScroll;
        }

        internal void Finish(DialogResult result)
        {
            DialogResult = result;
            ReturnToMenu();
        }

        private void CenterContent()
        {
            int available = _pnlScroll.Width - SystemInformation.VerticalScrollBarWidth;
            if (available <= 0) return;
            int width = Math.Clamp(available - LogicalToDeviceUnits(40), 810, LogicalToDeviceUnits(1560));
            _pnlScroll.SuspendLayout();
            _flowPage.SuspendLayout();
            try
            {
                _flowPage.Padding = new Padding(Math.Max(0, (available - width) / 2), 15, 0, 30);
                foreach (Control section in _flowPage.Controls) section.Width = width;
            }
            finally
            {
                _flowPage.ResumeLayout(true);
                _pnlScroll.ResumeLayout(true);
                _pnlScroll.PerformLayout();
            }
        }

        // Thanh nút Quay lại trang chủ
        private void BuildBackBar()
        {
            var pnlTopBar = new Panel
            {
                Size = new Size(1080, 38),
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 0, 10)
            };

            var btnBack = new Button
            {
                Text = "← Quay lại danh sách phim",
                AutoSize = true,
                MinimumSize = new Size(220, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(44, 34, 85),
                ForeColor = Color.FromArgb(243, 234, 40),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderColor = Color.FromArgb(243, 234, 40);
            btnBack.FlatAppearance.BorderSize = 1;
            btnBack.Click += (s, e) => Finish(DialogResult.Cancel);
            pnlTopBar.Height = Math.Max(pnlTopBar.Height, btnBack.PreferredSize.Height + 4);

            pnlTopBar.Controls.Add(btnBack);
            _flowPage.Controls.Add(pnlTopBar);
        }

        // Phần 1: Poster lớn bên trái + Thông tin & Nội dung bên phải
        private void BuildHeroSection()
        {
            var pnlHero = new Panel
            {
                Size = new Size(1080, 510),
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 0, 25)
            };

            var picPoster = new PictureBox
            {
                Bounds = new Rectangle(0, 0, 340, 500),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(30, 36, 64)
            };

            string imgPath = ImageHelper.ResPath(_movie.pathposterfile);
            if (!string.IsNullOrEmpty(_movie.pathposterfile) && File.Exists(imgPath))
            {
                try
                {
                    byte[] imgBytes = File.ReadAllBytes(imgPath);
                    using var ms = new MemoryStream(imgBytes);
                    using var rawImg = Image.FromStream(ms);
                    picPoster.Image = new Bitmap(rawImg);
                    picPoster.Disposed += (_, _) => picPoster.Image?.Dispose();
                }
                catch
                {
                    // Bỏ qua nếu file ảnh bị lỗi định dạng
                }
            }

            var lblTitle = new Label
            {
                Text = _movie.title.ToUpper(),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 22f, FontStyle.Bold),
                AutoEllipsis = true
            };

            var lblGenre = CreateMetaLabel($"🏷️  {_movie.genre}");
            var lblDuration = CreateMetaLabel($"🕒  {_movie.duration}'");
            var lblNation = CreateMetaLabel($"🌐  {_movie.nation}");
            var lblSub = CreateMetaLabel("💬  Phụ Đề");

            // Nhãn phân loại độ tuổi nền vàng
            var lblAgeBadge = new Label
            {
                Text = $"👤  {MovieCard.GetAgeDescription(_movie.age)}",
                BackColor = Color.FromArgb(243, 234, 40),
                ForeColor = Color.FromArgb(17, 23, 42),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8)
            };

            string releaseText = _movie.releasedate.HasValue
                ? _movie.releasedate.Value.ToString("dd/MM/yyyy")
                : "Đang cập nhật";

            // Khối NỘI DUNG PHIM
            var lblStoryHeader = new Label
            {
                Text = "NỘI DUNG PHIM",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold)
            };

            string synopsis = string.IsNullOrWhiteSpace(_movie.description)
                ? "Câu chuyện đầy kịch tính và cảm xúc trên màn ảnh rộng tại hệ thống rạp Cinestar. Đặt vé ngay để trải nghiệm chuẩn âm thanh sống động cùng hình ảnh sắc nét."
                : _movie.description;

            var lblStory = new Label
            {
                Text = synopsis,
                ForeColor = Color.FromArgb(210, 215, 230),
                Font = new Font("Segoe UI", 10f, FontStyle.Regular)
            };

            // Nút Xem Trailer
            var btnTrailer = new Button
            {
                Text = "▶  Xem Trailer",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(243, 234, 40),
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnTrailer.FlatAppearance.BorderColor = Color.FromArgb(243, 234, 40);
            btnTrailer.FlatAppearance.BorderSize = 1;
            btnTrailer.Click += (s, e) =>
            {
                MessageBox.Show($"Đang mở trailer phim: {_movie.title}", "Trailer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            pnlHero.Controls.Add(picPoster);
            pnlHero.Controls.Add(lblTitle);
            pnlHero.Controls.Add(lblGenre);
            pnlHero.Controls.Add(lblDuration);
            pnlHero.Controls.Add(lblNation);
            pnlHero.Controls.Add(lblSub);
            pnlHero.Controls.Add(lblAgeBadge);
            pnlHero.Controls.Add(lblStoryHeader);
            pnlHero.Controls.Add(lblStory);
            pnlHero.Controls.Add(btnTrailer);

            int previousWidth = 0;
            void FitHero()
            {
                if (previousWidth == pnlHero.Width) return;
                previousWidth = pnlHero.Width;
                int gap = LogicalToDeviceUnits(16);
                int posterWidth = Math.Min(pnlHero.Width / 3, LogicalToDeviceUnits(440));
                int left = posterWidth + 2 * gap;
                int width = Math.Max(1, pnlHero.Width - left);
                int y = 0;
                void Place(Label label, int spacing)
                {
                    label.UseMnemonic = false;
                    int height = label.GetPreferredSize(new Size(width, 0)).Height;
                    label.SetBounds(left, y, width, height + 4);
                    y = label.Bottom + spacing;
                }

                Place(lblTitle, gap);
                Place(lblGenre, gap);
                Place(lblDuration, gap);
                Place(lblNation, gap);
                Place(lblSub, gap);
                Place(lblAgeBadge, gap * 2);
                Place(lblStoryHeader, gap / 2);
                Place(lblStory, gap);
                btnTrailer.SetBounds(left, y, Math.Max(165, TextRenderer.MeasureText(btnTrailer.Text, btnTrailer.Font).Width + 2 * gap),
                    Math.Max(38, btnTrailer.Font.Height + gap));
                picPoster.SetBounds(0, 0, posterWidth, posterWidth * 25 / 17);
                pnlHero.Height = Math.Max(picPoster.Bottom, btnTrailer.Bottom);
            }

            pnlHero.SizeChanged += (_, _) => FitHero();
            FitHero();
            _flowPage.Controls.Add(pnlHero);
            btnTrailer.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(_movie.trailer) || _movie.trailer == "https://youtube.com")
                {
                    MessageBox.Show("Trailer của phim này đang được cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using var trailerPopup = new TrailerForm(_movie.title, _movie.trailer);
                trailerPopup.ShowDialog(this);
            };
        }

        private static Label CreateMetaLabel(string text)
        {
            return new Label
            {
                Text = text,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        
        

        private void RenderDateTabs()
        {
            _flowDates.SuspendLayout();
            _flowDates.Controls.Clear();

            string[] thuVN = { "Chủ Nhật", "Thứ Hai", "Thứ Ba", "Thứ Tư", "Thứ Năm", "Thứ Sáu", "Thứ Bảy" };

            for (int i = 0; i < 5; i++)
            {
                DateTime date = DateTime.Today.AddDays(i);
                bool isSelected = date.Date == _selectedDate.Date;

                var pnlDay = new Panel
                {
                    Size = new Size(125, 76),
                    Margin = new Padding(i == 0 ? 195 : 12, 0, 0, 0),
                    BackColor = isSelected ? Color.FromArgb(243, 234, 40) : Color.FromArgb(28, 34, 62),
                    Cursor = Cursors.Hand
                };

                var lblDayNum = new Label
                {
                    Text = date.ToString("dd/MM"),
                    Bounds = new Rectangle(0, 12, 125, 28),
                    Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                    ForeColor = isSelected ? Color.FromArgb(44, 34, 85) : Color.FromArgb(243, 234, 40),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Cursor = Cursors.Hand
                };

                var lblDayName = new Label
                {
                    Text = thuVN[(int)date.DayOfWeek],
                    Bounds = new Rectangle(0, 42, 125, 22),
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                    ForeColor = isSelected ? Color.FromArgb(44, 34, 85) : Color.White,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Cursor = Cursors.Hand
                };

                DateTime capturedDate = date;
                EventHandler selectAction = (s, e) =>
                {
                    _selectedDate = capturedDate;
                    RenderDateTabs();
                };

                pnlDay.Click += selectAction;
                lblDayNum.Click += selectAction;
                lblDayName.Click += selectAction;

                pnlDay.Controls.Add(lblDayNum);
                pnlDay.Controls.Add(lblDayName);
                _flowDates.Controls.Add(pnlDay);
            }

            _flowDates.ResumeLayout(true);
        }
        
    }
}
