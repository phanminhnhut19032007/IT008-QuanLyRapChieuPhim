using Microsoft.Web.WebView2.WinForms;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Cinema
{
    public class TrailerForm : Form
    {
        private readonly WebView2 _webView = new WebView2();
        private readonly string _rawUrl;

        public TrailerForm(string movieTitle, string trailerUrl)
        {
            _rawUrl = trailerUrl;

            Text = $"Trailer: {movieTitle}";
            Size = new Size(1024, 620);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.Sizable;
            BackColor = Color.Black;

            _webView.Dock = DockStyle.Fill;
            Controls.Add(_webView);

            this.Load += async (s, e) =>
            {
                try
                {
                    await _webView.EnsureCoreWebView2Async();

                    if (!string.IsNullOrWhiteSpace(_rawUrl) && Uri.TryCreate(_rawUrl, UriKind.Absolute, out var uri))
                    {
                        
                        _webView.Source = uri;
                    }
                    else
                    {
                        MessageBox.Show("Đường dẫn trailer không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Không thể tải trình phát video: {ex.Message}", "Lỗi phát Trailer", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            // Giải phóng WebView2 khi tắt cửa sổ để ngắt âm thanh ngay lập tức
            this.FormClosing += (s, e) =>
            {
                _webView.Dispose();
            };
        }
    }
}