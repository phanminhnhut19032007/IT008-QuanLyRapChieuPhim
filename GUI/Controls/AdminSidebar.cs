using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Cinema.Controls
{
    public class AdminSidebar : Panel
    {
        private static readonly Color SidebarBg = Color.FromArgb(22, 29, 54);
        private static readonly Color ItemHoverBg = Color.FromArgb(36, 45, 82);
        private static readonly Color ItemActiveBg = Color.FromArgb(44, 34, 85);
        private static readonly Color AccentYellow = Color.FromArgb(243, 234, 40);

        private const int ExpandedWidth = 220;
        private const int CollapsedWidth = 64;

        private bool _isExpanded = true;
        private string _activeKey = "MOVIES";

        private readonly Panel _pnlTop = new Panel();
        private readonly Button _btnToggle = new Button();
        private readonly Label _lblAdminTitle = new Label();
        private readonly FlowLayoutPanel _flowMenu = new FlowLayoutPanel();

        private readonly List<(string Key, string Icon, string Text, Button Btn, Panel Indicator)> _menuItems = new();

        // Sự kiện bắn ra khi Admin bấm vào 1 tab (trả về Key: "HOME", "MOVIES", "SHOWTIMES", "THEATERS", "TICKETS", "USERS")
        public event Action<string>? MenuItemClicked;

        public AdminSidebar()
        {
            Dock = DockStyle.Left;
            Width = ExpandedWidth;
            BackColor = SidebarBg;
            DoubleBuffered = true;

            BuildTopSection();
            BuildMenuSection();
        }

        private void BuildTopSection()
        {
            _pnlTop.Dock = DockStyle.Top;
            _pnlTop.Height = 56;
            _pnlTop.BackColor = Color.FromArgb(17, 23, 42);

            _btnToggle.Text = "☰";
            _btnToggle.Bounds = new Rectangle(12, 11, 40, 34);
            _btnToggle.FlatStyle = FlatStyle.Flat;
            _btnToggle.BackColor = Color.Transparent;
            _btnToggle.ForeColor = AccentYellow;
            _btnToggle.Font = new Font("Segoe UI", 13f, FontStyle.Bold);
            _btnToggle.Cursor = Cursors.Hand;
            _btnToggle.FlatAppearance.BorderSize = 0;
            _btnToggle.Click += (s, e) => ToggleSidebar();

            _lblAdminTitle.Text = "ADMIN PANEL";
            _lblAdminTitle.Bounds = new Rectangle(58, 15, 150, 26);
            _lblAdminTitle.ForeColor = AccentYellow;
            _lblAdminTitle.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            _lblAdminTitle.TextAlign = ContentAlignment.MiddleLeft;

            // Đường kẻ phân cách bên phải sidebar
            var dividerRight = new Panel
            {
                Dock = DockStyle.Right,
                Width = 1,
                BackColor = Color.FromArgb(45, 55, 90)
            };

            _pnlTop.Controls.Add(_btnToggle);
            _pnlTop.Controls.Add(_lblAdminTitle);
            Controls.Add(dividerRight);
            Controls.Add(_pnlTop);
        }

        private void BuildMenuSection()
        {
            _flowMenu.Dock = DockStyle.Fill;
            _flowMenu.FlowDirection = FlowDirection.TopDown;
            _flowMenu.WrapContents = false;
            _flowMenu.BackColor = SidebarBg;
            _flowMenu.Padding = new Padding(0, 12, 0, 12);

            // Danh sách các tab quản lý dành cho Admin
            AddMenuItem("MOVIES", "🎬", "Quản lý phim");
            AddMenuItem("SHOWTIMES", "🕒", "Suất chiếu");
            AddMenuItem("THEATERS", "🏛️", "Phòng & Ghế");
            AddMenuItem("SERVICES", "🍿", "Bắp nước");
            AddMenuItem("TICKETS", "📊", "Doanh thu");
            AddMenuItem("USERS", "👤", "Khách hàng");
            Controls.Add(_flowMenu);
            _flowMenu.BringToFront();

            SetActiveItem("MOVIES");
        }

        private void AddMenuItem(string key, string icon, string label)
        {
            var container = new Panel
            {
                Width = ExpandedWidth - 1,
                Height = 48,
                Margin = new Padding(0, 2, 0, 2),
                BackColor = SidebarBg
            };

            // Vạch vàng đánh dấu tab đang chọn
            var indicator = new Panel
            {
                Dock = DockStyle.Left,
                Width = 4,
                BackColor = Color.Transparent
            };

            var btn = new Button
            {
                Dock = DockStyle.Fill,
                Text = $"  {icon}    {label}",
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = SidebarBg,
                ForeColor = Color.FromArgb(215, 220, 235),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;

            btn.MouseEnter += (s, e) =>
            {
                if (_activeKey != key)
                    btn.BackColor = ItemHoverBg;
            };
            btn.MouseLeave += (s, e) =>
            {
                if (_activeKey != key)
                    btn.BackColor = SidebarBg;
            };

            btn.Click += (s, e) =>
            {
                SetActiveItem(key);
                MenuItemClicked?.Invoke(key);
            };

            container.Controls.Add(btn);
            container.Controls.Add(indicator);
            _flowMenu.Controls.Add(container);

            _menuItems.Add((key, icon, label, btn, indicator));
        }

        public void SetActiveItem(string key)
        {
            _activeKey = key;
            foreach (var item in _menuItems)
            {
                bool isActive = item.Key == key;
                item.Btn.BackColor = isActive ? ItemActiveBg : SidebarBg;
                item.Btn.ForeColor = isActive ? AccentYellow : Color.FromArgb(215, 220, 235);
                item.Indicator.BackColor = isActive ? AccentYellow : Color.Transparent;
            }
        }

        public void ToggleSidebar()
        {
            _isExpanded = !_isExpanded;
            SuspendLayout();

            Width = _isExpanded ? ExpandedWidth : CollapsedWidth;
            _lblAdminTitle.Visible = _isExpanded;

            foreach (var item in _menuItems)
            {
                if (item.Btn.Parent != null)
                    item.Btn.Parent.Width = Width - 1;

                item.Btn.Text = _isExpanded
                    ? $"  {item.Icon}    {item.Text}"
                    : $"  {item.Icon}";
            }

            ResumeLayout(true);
        }
    }
}