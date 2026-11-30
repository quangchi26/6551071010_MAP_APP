using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HotelManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.BaoCao
{
    public partial class FormBaoCaoThongKe : Form
    {
        private readonly CultureInfo viVN = new CultureInfo("vi-VN");

        // Data holders for chart drawing
        private class LoaiPhongThongKe
        {
            public string TenLoaiPhong { get; set; } = "";
            public decimal DoanhThu { get; set; }
            public int SoLuongDat { get; set; }
        }

        private class DichVuThongKe
        {
            public string TenDichVu { get; set; } = "";
            public decimal DoanhThu { get; set; }
            public int SoLuong { get; set; }
        }

        private List<LoaiPhongThongKe> _thongKeLoaiPhong = new List<LoaiPhongThongKe>();
        private List<DichVuThongKe> _thongKeDichVu = new List<DichVuThongKe>();

        private readonly Color[] _chartColors = new Color[]
        {
            Color.FromArgb(41, 128, 185),   // Blue
            Color.FromArgb(230, 126, 34),   // Orange
            Color.FromArgb(39, 174, 96),    // Green
            Color.FromArgb(142, 68, 173),   // Purple
            Color.FromArgb(231, 76, 60),    // Red
            Color.FromArgb(241, 196, 15),   // Yellow
            Color.FromArgb(26, 188, 156),   // Turquoise
            Color.FromArgb(52, 73, 94)      // Dark Slate
        };

        public FormBaoCaoThongKe()
        {
            InitializeComponent();
        }

        private void FormBaoCaoThongKe_Load(object? sender, EventArgs e)
        {
            dtpTuNgay.Value = new DateTime(DateTime.Today.Year, 1, 1);
            dtpDenNgay.Value = DateTime.Today;
            TaiDuLieuThongKe();
        }

        private void btnXemThongKe_Click(object? sender, EventArgs e)
        {
            TaiDuLieuThongKe();
        }

        private void TaiDuLieuThongKe()
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1).AddTicks(-1);

            try
            {
                using var db = new HotelManagementContext();

                // Lấy các chi tiết đặt phòng trong khoảng thời gian đã chọn
                var dsCTDP = db.Ctdps
                    .AsNoTracking()
                    .Include(c => c.MaPhNavigation)
                        .ThenInclude(p => p.MaLphNavigation)
                    .Include(c => c.Ctdvs)
                        .ThenInclude(v => v.MaDvNavigation)
                    .Where(c => c.DaXoa != true && c.CheckIn >= tuNgay && c.CheckIn <= denNgay)
                    .ToList();

                // 1. Tổng doanh thu thuê phòng
                decimal tongTienPhong = dsCTDP.Sum(c => c.ThanhTien ?? 0m);
                lblValCard1.Text = tongTienPhong.ToString("N0", viVN) + " VND";

                // 2. Tổng doanh thu dịch vụ
                decimal tongTienDV = dsCTDP
                    .SelectMany(c => c.Ctdvs.Where(v => v.DaXoa != true))
                    .Sum(v => v.ThanhTien ?? (v.Sl * (v.MaDvNavigation?.DonGia ?? 0m)));
                lblValCard2.Text = tongTienDV.ToString("N0", viVN) + " VND";

                // 3. Tổng số lượt đặt phòng
                int soPhongDat = dsCTDP.Count;
                lblValCard3.Text = soPhongDat.ToString();

                // Thống kê theo loại phòng
                _thongKeLoaiPhong = dsCTDP
                    .GroupBy(c => c.MaPhNavigation?.MaLphNavigation?.TenLph ?? "Khác")
                    .Select(g => new LoaiPhongThongKe
                    {
                        TenLoaiPhong = g.Key,
                        DoanhThu = g.Sum(x => x.ThanhTien ?? 0m),
                        SoLuongDat = g.Count()
                    })
                    .OrderByDescending(x => x.DoanhThu)
                    .ToList();

                // Thống kê theo dịch vụ
                _thongKeDichVu = dsCTDP
                    .SelectMany(c => c.Ctdvs.Where(v => v.DaXoa != true))
                    .GroupBy(v => v.MaDvNavigation?.TenDv ?? "Dịch vụ khác")
                    .Select(g => new DichVuThongKe
                    {
                        TenDichVu = g.Key,
                        DoanhThu = g.Sum(x => x.ThanhTien ?? (x.Sl * (x.MaDvNavigation?.DonGia ?? 0m))),
                        SoLuong = g.Sum(x => x.Sl)
                    })
                    .OrderByDescending(x => x.DoanhThu)
                    .ToList();

                // 4. Loại phòng doanh thu cao nhất
                var topDoanhThuPhong = _thongKeLoaiPhong.FirstOrDefault();
                if (topDoanhThuPhong != null && topDoanhThuPhong.DoanhThu > 0)
                {
                    lblValRank1.Text = $"{topDoanhThuPhong.TenLoaiPhong} ({topDoanhThuPhong.DoanhThu.ToString("N0", viVN)} VND)";
                }
                else
                {
                    lblValRank1.Text = "Chưa có số liệu";
                }

                // 5. Loại phòng được đặt nhiều nhất
                var topDatPhong = _thongKeLoaiPhong.OrderByDescending(x => x.SoLuongDat).FirstOrDefault();
                if (topDatPhong != null && topDatPhong.SoLuongDat > 0)
                {
                    lblValRank2.Text = $"{topDatPhong.TenLoaiPhong} ({topDatPhong.SoLuongDat} lượt)";
                }
                else
                {
                    lblValRank2.Text = "Chưa có số liệu";
                }

                // 6. Dịch vụ doanh thu cao nhất
                var topDV = _thongKeDichVu.FirstOrDefault();
                if (topDV != null && topDV.DoanhThu > 0)
                {
                    lblValRank3.Text = $"{topDV.TenDichVu} ({topDV.DoanhThu.ToString("N0", viVN)} VND)";
                }
                else
                {
                    lblValRank3.Text = "Chưa có số liệu";
                }

                // Yêu cầu vẽ lại biểu đồ
                panelPieChart.Invalidate();
                panelBarDoanhThu.Invalidate();
                panelBarSoLuong.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải báo cáo thống kê: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void panelPieChart_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (_thongKeDichVu.Count == 0 || _thongKeDichVu.All(x => x.SoLuong == 0))
            {
                using var font = new Font("Segoe UI", 10F, FontStyle.Italic);
                using var brush = new SolidBrush(Color.Gray);
                g.DrawString("Chưa có dữ liệu sử dụng dịch vụ trong khoảng thời gian này.", font, brush, 30, 150);
                return;
            }

            int totalCount = _thongKeDichVu.Sum(x => x.SoLuong);
            if (totalCount <= 0) return;

            // Vị trí hình tròn
            Rectangle pieRect = new Rectangle(30, 80, 220, 220);
            float startAngle = 0;

            for (int i = 0; i < _thongKeDichVu.Count; i++)
            {
                var item = _thongKeDichVu[i];
                float sweepAngle = (float)item.SoLuong / totalCount * 360f;
                Color col = _chartColors[i % _chartColors.Length];

                using (var brush = new SolidBrush(col))
                {
                    g.FillPie(brush, pieRect, startAngle, sweepAngle);
                }
                using (var pen = new Pen(Color.White, 2f))
                {
                    g.DrawPie(pen, pieRect, startAngle, sweepAngle);
                }

                startAngle += sweepAngle;
            }

            // Vẽ Chú thích (Legend)
            int legendX = 275;
            int legendY = 80;
            using var legendFont = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            using var textBrush = new SolidBrush(Color.Black);

            for (int i = 0; i < Math.Min(_thongKeDichVu.Count, 8); i++)
            {
                var item = _thongKeDichVu[i];
                Color col = _chartColors[i % _chartColors.Length];

                using (var brush = new SolidBrush(col))
                {
                    g.FillRectangle(brush, legendX, legendY + (i * 32), 16, 16);
                }
                g.DrawRectangle(Pens.Gray, legendX, legendY + (i * 32), 16, 16);

                string label = $"{item.TenDichVu} ({item.SoLuong})";
                if (label.Length > 20) label = label.Substring(0, 18) + "...";
                g.DrawString(label, legendFont, textBrush, legendX + 24, legendY + (i * 32));
            }
        }

        private void panelBarDoanhThu_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (_thongKeLoaiPhong.Count == 0 || _thongKeLoaiPhong.All(x => x.DoanhThu == 0))
            {
                using var font = new Font("Segoe UI", 10F, FontStyle.Italic);
                using var brush = new SolidBrush(Color.Gray);
                g.DrawString("Chưa có dữ liệu doanh thu thuê phòng trong khoảng thời gian này.", font, brush, 40, 100);
                return;
            }

            int originX = 90;
            int originY = 240;
            int plotWidth = 460;
            int plotHeight = 170;

            decimal maxVal = _thongKeLoaiPhong.Max(x => x.DoanhThu);
            if (maxVal <= 0) maxVal = 1000000;
            maxVal = Math.Ceiling(maxVal / 500000m) * 500000m;

            // Trục tọa độ
            using var axisPen = new Pen(Color.FromArgb(180, 180, 180), 1f);
            using var fontAxis = new Font("Segoe UI", 8F, FontStyle.Regular);
            using var textBrush = new SolidBrush(Color.FromArgb(70, 70, 70));

            // Đường ngang và nhãn trục Y
            int steps = 4;
            for (int i = 0; i <= steps; i++)
            {
                int y = originY - (int)(i * (plotHeight / (float)steps));
                decimal labelVal = maxVal * i / steps;
                g.DrawLine(axisPen, originX - 5, y, originX + plotWidth, y);
                string yLabel = labelVal >= 1000000 ? (labelVal / 1000000m).ToString("0.#") + "M" : (labelVal / 1000m).ToString("0") + "k";
                g.DrawString(yLabel, fontAxis, textBrush, originX - 45, y - 7);
            }

            g.DrawLine(axisPen, originX, originY - plotHeight, originX, originY);

            // Cột giá trị
            int barCount = _thongKeLoaiPhong.Count;
            int slotWidth = plotWidth / Math.Max(1, barCount);
            int barWidth = Math.Min(50, slotWidth - 20);

            using var barBrush = new SolidBrush(Color.FromArgb(52, 152, 219));
            using var fontLabel = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            using var fontValue = new Font("Segoe UI", 8F, FontStyle.Bold);

            for (int i = 0; i < barCount; i++)
            {
                var item = _thongKeLoaiPhong[i];
                int barHeight = (int)((item.DoanhThu / maxVal) * plotHeight);
                int barX = originX + (i * slotWidth) + (slotWidth - barWidth) / 2;
                int barY = originY - barHeight;

                g.FillRectangle(barBrush, barX, barY, barWidth, barHeight);
                g.DrawRectangle(Pens.SteelBlue, barX, barY, barWidth, barHeight);

                // Nhãn giá trị trên cột
                string valText = item.DoanhThu >= 1000000 ? (item.DoanhThu / 1000000m).ToString("0.##") + "M" : item.DoanhThu.ToString("N0");
                g.DrawString(valText, fontValue, textBrush, barX - 5, barY - 16);

                // Nhãn tên loại phòng
                string name = item.TenLoaiPhong;
                if (name.Length > 10) name = name.Substring(0, 9) + "..";
                g.DrawString(name, fontLabel, textBrush, barX - 5, originY + 8);
            }
        }

        private void panelBarSoLuong_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (_thongKeLoaiPhong.Count == 0 || _thongKeLoaiPhong.All(x => x.SoLuongDat == 0))
            {
                using var font = new Font("Segoe UI", 10F, FontStyle.Italic);
                using var brush = new SolidBrush(Color.Gray);
                g.DrawString("Chưa có dữ liệu đặt phòng trong khoảng thời gian này.", font, brush, 40, 100);
                return;
            }

            int originX = 80;
            int originY = 240;
            int plotWidth = 470;
            int plotHeight = 170;

            int maxVal = _thongKeLoaiPhong.Max(x => x.SoLuongDat);
            if (maxVal <= 0) maxVal = 5;
            maxVal = ((maxVal + 4) / 5) * 5;

            // Trục tọa độ
            using var axisPen = new Pen(Color.FromArgb(180, 180, 180), 1f);
            using var fontAxis = new Font("Segoe UI", 8F, FontStyle.Regular);
            using var textBrush = new SolidBrush(Color.FromArgb(70, 70, 70));

            // Đường ngang và nhãn trục Y
            int steps = 5;
            for (int i = 0; i <= steps; i++)
            {
                int y = originY - (int)(i * (plotHeight / (float)steps));
                int labelVal = maxVal * i / steps;
                g.DrawLine(axisPen, originX - 5, y, originX + plotWidth, y);
                g.DrawString(labelVal.ToString(), fontAxis, textBrush, originX - 30, y - 7);
            }

            g.DrawLine(axisPen, originX, originY - plotHeight, originX, originY);

            // Cột giá trị
            int barCount = _thongKeLoaiPhong.Count;
            int slotWidth = plotWidth / Math.Max(1, barCount);
            int barWidth = Math.Min(50, slotWidth - 20);

            using var barBrush = new SolidBrush(Color.FromArgb(70, 130, 180));
            using var fontLabel = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            using var fontValue = new Font("Segoe UI", 8.5F, FontStyle.Bold);

            for (int i = 0; i < barCount; i++)
            {
                var item = _thongKeLoaiPhong[i];
                int barHeight = (int)(((float)item.SoLuongDat / maxVal) * plotHeight);
                int barX = originX + (i * slotWidth) + (slotWidth - barWidth) / 2;
                int barY = originY - barHeight;

                g.FillRectangle(barBrush, barX, barY, barWidth, barHeight);
                g.DrawRectangle(Pens.DarkSlateGray, barX, barY, barWidth, barHeight);

                // Nhãn giá trị trên cột
                g.DrawString(item.SoLuongDat.ToString(), fontValue, textBrush, barX + (barWidth / 2) - 5, barY - 18);

                // Nhãn tên loại phòng
                string name = item.TenLoaiPhong;
                if (name.Length > 10) name = name.Substring(0, 9) + "..";
                g.DrawString(name, fontLabel, textBrush, barX - 5, originY + 8);
            }
        }
    }
}
