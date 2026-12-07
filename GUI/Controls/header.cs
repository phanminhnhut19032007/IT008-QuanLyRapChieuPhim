using Cinema.FuntionHelper;
using QuanLyRapChieuPhim.DTO;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.Design; 

namespace Cinema.Controls
{
    public class Header : UserControl
    {
        public RoundedSearchBox txtSearch = new RoundedSearchBox()
        {
            Bounds = new Rectangle(560,25, 280 , 45),
            BorderRadius = 18
        };
        Panel line = new Panel
        {
            Bounds = new Rectangle(90 ,100, 1080, 1),
            BackColor = Color.FromArgb(220, 224, 230) // Xám vừa đủ rõ trên nền trắng
        };
        private readonly ContextMenuStrip _userMenu = new ContextMenuStrip();
        PictureBox logoDangNhap = new PictureBox()
        {
            Bounds = new Rectangle(850, 35, 35, 32), // Kích thước 28x28, Y = 35 ngang hàng với chữ
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.Transparent
       
        };
        Button btnBook;
        Button btnLichSuVe;
        public event EventHandler? ProfileClicked;
        public event EventHandler? LogoutClicked;
        public Button btnUser { get; } = new Button();
        public Header()
        {

            Bounds = new Rectangle(90, 0, 1080, 99); 
            DoubleBuffered = true;

            var pnlTop = new Panel { Bounds = new Rectangle(0, 0, 1080, 99) };
            Control  logo;
            string logoPath = ImageHelper.ResPath("logo.jpg");
            if (File.Exists(logoPath)){
                logo = new PictureBox
                {
                    Bounds = new Rectangle(0, 8, 110, 90),
                    SizeMode = PictureBoxSizeMode.Zoom, // picture tu dong co gian ben trong khung 
                    Image = Image.FromFile(logoPath)    
                };
            }
            else
            {
                logo = new Label
                {
                    Text = "Cinema",
                    Bounds = new Rectangle(20, 8, 150, 48),
                    ForeColor = Color.FromArgb(255, 120, 0),
                    Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleLeft
                };
            }
            string bgPath = ImageHelper.ResPath("header_bg.png"); // Đổi tên đúng với file ảnh của bạn
            if (File.Exists(bgPath))
            {
                pnlTop.BackgroundImage = Image.FromFile(bgPath);
                pnlTop.BackgroundImageLayout = ImageLayout.Stretch;

            }
            string DangNhapPath = ImageHelper.ResPath("login2.png");
            if (File.Exists(DangNhapPath))
            {
                logoDangNhap.Image = Image.FromFile(DangNhapPath);
            }
            logo.Cursor = Cursors.Hand;
             btnBook = Make_Button("🎫Đặt vé ngay", Color.FromArgb(255, 120, 0), Color.White, new Rectangle(200, 25, 140, 45));
             btnLichSuVe = Make_Button("🍿Xem lịch sử vé", Color.DarkViolet, Color.White, new Rectangle(350, 25, 160, 45));

            btnUser.Bounds = new Rectangle(890, 28, 185, 42);
            btnUser.FlatStyle = FlatStyle.Flat;
            btnUser.FlatAppearance.BorderSize = 0;
            btnUser.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 255, 255, 255);
            btnUser.BackColor = Color.Transparent;
            btnUser.ForeColor = Color.White; // Đổi thành Color.Black nếu header_bg.png của bạn có nền sáng
            btnUser.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            btnUser.TextAlign = ContentAlignment.MiddleLeft;
            btnUser.AutoEllipsis = true;
            btnUser.Cursor = Cursors.Hand;
            if (string.IsNullOrEmpty(Session.TenDangNhap) == true)
            {
                btnUser.Text = "Xin chao User";
            }
            else
            {
                btnUser.Text = "Xin chào" + Session.TenDangNhap;
            }
                pnlTop.Controls.Add(logo);
            pnlTop.Controls.Add(btnBook);
            pnlTop.Controls.Add(btnLichSuVe);
            pnlTop.Controls.Add(btnUser);
            pnlTop.Controls.Add(txtSearch);
            pnlTop.Controls.Add(logoDangNhap);
            
           
            this.Controls.Add(pnlTop);
            this.Controls.Add(line);
            BuildUserDropdownMenu();
            SetupUserButtonEvents();

        }
        private void BuildUserDropdownMenu()
        {
            _userMenu.Renderer = new DarkMenuRenderer();
            _userMenu.ShowImageMargin = false;
            _userMenu.BackColor = Color.FromArgb(28, 34, 62);
            _userMenu.ForeColor = Color.White;
            _userMenu.Font = new Font("Segoe UI", 10f, FontStyle.Bold);

            var itemProfile = new ToolStripMenuItem("👤   Thông tin cá nhân")
            {
                Padding = new Padding(12, 8, 16, 8),
                ForeColor = Color.White
            };
            itemProfile.Click += (s, e) => ProfileClicked?.Invoke(this, EventArgs.Empty);

            var itemLogout = new ToolStripMenuItem("🚪   Đăng xuất")
            {
                Padding = new Padding(12, 8, 16, 8),
                ForeColor = Color.FromArgb(255, 110, 110)
            };
            itemLogout.Click += (s, e) => LogoutClicked?.Invoke(this, EventArgs.Empty);

            _userMenu.Items.Add(itemProfile);
            _userMenu.Items.Add(new ToolStripSeparator());
            _userMenu.Items.Add(itemLogout);
        }

        private void SetupUserButtonEvents()
        {
            // Di chuột vào hoặc bấm vào tên người dùng -> xổ ngay menu 2 dòng
            btnUser.MouseEnter += (s, e) =>
            {
                if (!_userMenu.Visible)
                {
                    _userMenu.Show(btnUser, new Point(0, btnUser.Height + 2));
                }
            };

            btnUser.Click += (s, e) =>
            {
                _userMenu.Show(btnUser, new Point(0, btnUser.Height + 2));
            };
        }

        /// <summary>
        /// Truyền thông tin tài khoản từ LoginForm sang Header khi mở MainForm
        /// </summary>
        private class DarkMenuRenderer : ToolStripProfessionalRenderer
        {
            public DarkMenuRenderer() : base(new DarkColorTable()) { }

            protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
            {
                var rect = new Rectangle(Point.Empty, e.Item.Size);
                Color bg = e.Item.Selected
                    ? Color.FromArgb(44, 34, 85)
                    : Color.FromArgb(28, 34, 62);

                using var brush = new SolidBrush(bg);
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        private class DarkColorTable : ProfessionalColorTable
        {
            public override Color ToolStripDropDownBackground => Color.FromArgb(28, 34, 62);
            public override Color MenuBorder => Color.FromArgb(243, 234, 40);
            public override Color SeparatorDark => Color.FromArgb(60, 70, 110);
            public override Color SeparatorLight => Color.Transparent;
        }

        public static Button Make_Button(string text, Color back, Color fore, Rectangle Bound, float fontsize = 10f)
        {
            Button b = new Button
            {
                Text = text,
                BackColor = back,
                Bounds = Bound,
                ForeColor = fore,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", fontsize, FontStyle.Bold),
                UseVisualStyleBackColor = false,
                Cursor = Cursors.Hand
            };
            return b;
        }

    }
}
