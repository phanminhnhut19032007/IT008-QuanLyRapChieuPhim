using Cinema.GUI.Forms.SqlServer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Controls
{
    public class MovieTabBar : UserControl
    {
        public event    Action<int>? TabChanged;
        private int selectedTab = 1;
        private readonly Label lblDangChieu;
        private readonly Label lblSapChieu;
        private readonly Panel indicator; // Thanh gạch chân của tab đang chọn
        
        // Bảng màu lấy chuẩn theo ảnh mẫu Cinestar
        private readonly Color ActiveBg = CinemaTheme.Selection;
        private readonly Color InactiveBg = CinemaTheme.Background;
        private readonly Color ActiveText = CinemaTheme.Accent;
        private readonly Color InactiveText = Color.White;
        public MovieTabBar()
        {
           
            Size = new Size(1080, 60   );
            int halfwidth = 1080 / 2;
            DoubleBuffered = true;
            lblDangChieu = new Label()
            {
                Text = "PHIM ĐANG CHIẾU",
                
                Bounds = new Rectangle(0, 0, halfwidth, Height-4),
                Font = new Font("Bahnschrift Condensed", 18f,FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            lblSapChieu = new Label
            {
                Text = "PHIM SẮP CHIẾU",
                Bounds = new Rectangle(halfwidth, 0, halfwidth, Height-4),
                Font = new Font("Bahnschrift Condensed", 18f,FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            indicator = new Panel()
            {
                Size = new Size(halfwidth , 4),
                Location = new Point(0, Height - 4),
                BackColor = CinemaTheme.Accent
            };
            SelectTab(1);
            lblDangChieu.Click += LblDangChieu_Click;
            lblSapChieu.Click += LblSapChieu_Click;
            Controls.Add(lblDangChieu);
            Controls.Add(lblSapChieu);
            Controls.Add(indicator);
            SizeChanged += (_, _) =>
            {
                int half = ClientSize.Width / 2;
                lblDangChieu.Width = half;
                lblSapChieu.SetBounds(half, 0, ClientSize.Width - half, Height - 4);
                PositionIndicator();
            };

        }
        private void PositionIndicator()
        {
            var tab = selectedTab == 1 ? lblDangChieu : lblSapChieu;
            indicator.SetBounds(tab.Left, Height - 4, tab.Width, 4);
        }

        public void SelectTab(int index_)
        {
            selectedTab = index_;
            PositionIndicator();
            if(index_ == 1)
             {
                lblDangChieu.BackColor = ActiveBg;    // Nền đỏ cho tab đang chọn
                lblDangChieu.ForeColor = ActiveText;
                lblSapChieu.BackColor = InactiveBg;   // Nền tối cho tab còn lại
                lblSapChieu.ForeColor = InactiveText;
            }
             if(index_ == 2)
             {
                lblDangChieu.BackColor = InactiveBg;
                lblDangChieu.ForeColor = InactiveText;
                lblSapChieu.BackColor = ActiveBg;
                lblSapChieu.ForeColor = ActiveText;
            }
            TabChanged?.Invoke(index_);

        } 
        private void LblSapChieu_Click(object? sender, EventArgs e)
        {
            SelectTab(2);
        }

        private void LblDangChieu_Click(object? sender, EventArgs e)
        {
            SelectTab(1);
        }  
    }
}
