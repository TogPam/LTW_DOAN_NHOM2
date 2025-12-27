using MvcDatVePhim.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MvcDatVePhim.Controllers
{
    public class HomeController : Controller
    {
        private CinemaBookingDBEntities db = new CinemaBookingDBEntities();

        public ActionResult Index(int? thang, int? nam)
        {
            // 1. Khởi tạo - Lấy tháng/năm từ URL hoặc mặc định là tháng hiện tại
            DateTime today = DateTime.Today;
            int thangHienTai = DateTime.Now.Month;
            int namHienTai = DateTime.Now.Year;

            int thangXem = thang ?? thangHienTai;
            int namXem = nam ?? namHienTai;

            var model = new DashboardViewModel();
            model.ThangHienTai = thangXem;
            model.NamHienTai = namXem;

            // 2. Doanh thu THÁNG ĐANG XEM (Chỉ tính những vé Đã thanh toán)
            model.DoanhThuHomNay = db.Bookings
                .Where(b => b.BookingDate.HasValue &&
                            b.BookingDate.Value.Month == thangXem &&
                            b.BookingDate.Value.Year == namXem &&
                            b.Status == "Đã thanh toán")
                .Sum(b => (decimal?)b.TotalAmount) ?? 0;

            // 3. Vé đã bán THÁNG ĐANG XEM
            model.SoVeBanRa = db.Tickets
                .Count(t => t.Booking.BookingDate.HasValue &&
                            t.Booking.BookingDate.Value.Month == thangXem &&
                            t.Booking.BookingDate.Value.Year == namXem);

            // 4. Phim đang chiếu (IsActive = 1)
            model.SoPhimDangChieu = db.Movies.Count(m => m.IsActive == true);

            // 5. Khách hàng mới (Đăng ký trong tháng đang xem)
            model.SoKhachHangMoi = db.Customers
                .Count(c => c.RegisterDate.HasValue &&
                            c.RegisterDate.Value.Month == thangXem &&
                            c.RegisterDate.Value.Year == namXem);

            // 6. Dữ liệu biểu đồ cột - Số vé bán trong 30 ngày của tháng đang xem
            int soNgayTrongThang = DateTime.DaysInMonth(namXem, thangXem);
            var daysInCurrentMonth = Enumerable.Range(1, soNgayTrongThang)
                .Select(day => new DateTime(namXem, thangXem, day))
                .ToList();

            model.DanhSachNhan = daysInCurrentMonth.Select(d => d.ToString("dd/MM")).ToList();

            model.DuLieuVeTheoNgay = daysInCurrentMonth.Select(d =>
                db.Tickets.Count(t => t.Booking.BookingDate.HasValue &&
                                     System.Data.Entity.DbFunctions.TruncateTime(t.Booking.BookingDate) == d.Date)
            ).ToList();

            // 7. DOANH THU THEO 12 THÁNG (Biểu đồ chính)
            model.DoanhThuTheoThang = Enumerable.Range(1, 12).Select(month =>
                db.Bookings
                    .Where(b => b.BookingDate.HasValue &&
                               b.BookingDate.Value.Year == namXem &&
                               b.BookingDate.Value.Month == month &&
                               b.Status == "Đã thanh toán")
                    .Sum(b => (decimal?)b.TotalAmount) ?? 0
            ).ToList();

            model.DanhSachThang = new List<string>
            {
                "Tháng 1", "Tháng 2", "Tháng 3", "Tháng 4", "Tháng 5", "Tháng 6",
                "Tháng 7", "Tháng 8", "Tháng 9", "Tháng 10", "Tháng 11", "Tháng 12"
            };

            // 8. Danh sách TẤT CẢ VÉ trong tháng đang xem (Không giới hạn 5 vé)
            model.DanhSachVeGanDay = db.Tickets
                .Where(t => t.Booking.BookingDate.HasValue &&
                           t.Booking.BookingDate.Value.Month == thangXem &&
                           t.Booking.BookingDate.Value.Year == namXem)
                .OrderByDescending(t => t.Booking.BookingDate)
                .ToList();

            // 9. Tính phần trăm tăng/giảm so với tháng trước
            int thangTruoc = thangXem == 1 ? 12 : thangXem - 1;
            int namThangTruoc = thangXem == 1 ? namXem - 1 : namXem;

            var doanhThuThangTruoc = db.Bookings
                .Where(b => b.BookingDate.HasValue &&
                           b.BookingDate.Value.Month == thangTruoc &&
                           b.BookingDate.Value.Year == namThangTruoc &&
                           b.Status == "Đã thanh toán")
                .Sum(b => (decimal?)b.TotalAmount) ?? 0;

            if (doanhThuThangTruoc > 0)
            {
                model.TyLeDoanhThu = ((model.DoanhThuHomNay - doanhThuThangTruoc) / doanhThuThangTruoc) * 100;
            }

            var soVeThangTruoc = db.Tickets
                .Count(t => t.Booking.BookingDate.HasValue &&
                           t.Booking.BookingDate.Value.Month == thangTruoc &&
                           t.Booking.BookingDate.Value.Year == namThangTruoc);

            if (soVeThangTruoc > 0)
            {
                model.TyLeVeBan = ((decimal)(model.SoVeBanRa - soVeThangTruoc) / soVeThangTruoc) * 100;
            }

            // 10. Kiểm tra có thể tiến hay không (Không cho tiến quá tháng hiện tại)
            model.CoTheTien = !(thangXem == thangHienTai && namXem == namHienTai);

            return View(model);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}