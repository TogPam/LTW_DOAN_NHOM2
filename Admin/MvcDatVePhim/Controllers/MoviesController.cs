using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using MvcDatVePhim.Models;

namespace MvcDatVePhim.Controllers
{
    public class MoviesController : Controller
    {
        private CinemaBookingDBEntities db = new CinemaBookingDBEntities();

        // GET: Movies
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
        public ActionResult DanhSach()
        {
            return View(db.Movies.ToList());
        }
        // GET: Movies/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Movie movie = db.Movies.Find(id);
            if (movie == null)
            {
                return HttpNotFound();
            }

            return View(movie);
        }

        // GET: Movies/Create
        public ActionResult Create()
        {
            ViewBag.Genres = db.Genres.ToList();

            // Hoặc dùng SelectList cho dropdown
            ViewBag.GenreList = new SelectList(db.Genres, "GenreId", "GenreName");

            return View();
        }

        // POST: Movies/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MovieName,Duration,ReleaseDate,Description,PosterUrl,IsActive,Director,Actors")] Movie movie, int[] selectedGenres)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (movie.IsActive == null) movie.IsActive = true;

                    db.Movies.Add(movie);
                    db.SaveChanges(); // Lấy MovieId

                    // ✅ THÊM THỂ LOẠI BẰNG SQL
                    if (selectedGenres != null && selectedGenres.Length > 0)
                    {
                        foreach (var genreId in selectedGenres)
                        {
                            db.Database.ExecuteSqlCommand(
                                "INSERT INTO Movie_Genre (MovieId, GenreId) VALUES ({0}, {1})",
                                movie.MovieId, genreId
                            );
                        }
                    }

                    TempData["Success"] = "Thêm phim thành công!";
                    return RedirectToAction("DanhSach");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi: " + ex.Message);
                }
            }

            ViewBag.Genres = db.Genres.ToList();
            return View(movie);
        }
        // GET: Movies/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Movie movie = db.Movies.Find(id);
            if (movie == null)
            {
                return HttpNotFound();
            }
            return View(movie);
        }

        // POST: Movies/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MovieId,MovieName,Duration,ReleaseDate,Description,PosterUrl,IsActive,Director,Actors")] Movie movie, int[] selectedGenres)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var movieInDb = db.Movies.Find(movie.MovieId);
                    if (movieInDb == null) return HttpNotFound();

                    movieInDb.MovieName = movie.MovieName;
                    movieInDb.Duration = movie.Duration;
                    movieInDb.ReleaseDate = movie.ReleaseDate;
                    movieInDb.Description = movie.Description;
                    movieInDb.PosterUrl = movie.PosterUrl;
                    movieInDb.Director = movie.Director;
                    movieInDb.Actors = movie.Actors;

                    string isActiveVal = Request.Form["IsActive"];
                    movieInDb.IsActive = (isActiveVal != null && isActiveVal.ToLower().Contains("true"));

                    // ✅ XÓA THỂ LOẠI CŨ
                    db.Database.ExecuteSqlCommand(
                        "DELETE FROM Movie_Genre WHERE MovieId = {0}",
                        movie.MovieId
                    );

                    // ✅ THÊM THỂ LOẠI MỚI
                    if (selectedGenres != null && selectedGenres.Length > 0)
                    {
                        foreach (var genreId in selectedGenres)
                        {
                            db.Database.ExecuteSqlCommand(
                                "INSERT INTO Movie_Genre (MovieId, GenreId) VALUES ({0}, {1})",
                                movie.MovieId, genreId
                            );
                        }
                    }

                    db.SaveChanges();
                    TempData["Success"] = "Cập nhật phim thành công!";
                    return RedirectToAction("DanhSach");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi: " + ex.Message);
                }
            }

            ViewBag.Genres = db.Genres.ToList();
            return View(movie);
        }


        // GET: Movies/Delete/5 - Kiểm tra + Hiển thị cảnh báo
        public ActionResult Delete(int? id)
            {
                if (id == null)
                {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                }

                // Lấy phim + đếm dữ liệu liên quan (EAGER LOADING để tránh N+1 query)
                var movie = db.Movies
                    .Include(m => m.Showtimes.Select(s => s.Bookings))  // Lấy Showtime -> Booking
                    .FirstOrDefault(m => m.MovieId == id);

                if (movie == null)
                {
                    return HttpNotFound();
                }

                // ✅ KIỂM TRA DỮ LIỆU LIÊN QUAN (QUAN TRỌNG!)
                int soShowtime = movie.Showtimes.Count();
                int soBooking = movie.Showtimes.Sum(s => s.Bookings.Count());
                int soTicket = db.Tickets.Count(t => t.Booking.Showtime.MovieId == id); // Tổng vé

                ViewBag.CoTheXoaCung = (soShowtime == 0 && soBooking == 0 && soTicket == 0);
                ViewBag.SoShowtime = soShowtime;
                ViewBag.SoBooking = soBooking;
                ViewBag.SoTicket = soTicket;
                ViewBag.TongDuLieuLienQuan = soShowtime + soBooking + soTicket;

                return View(movie);
            }

        // POST: Movies/Delete/5 - XÓA CỨNG nếu được phép
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var movie = db.Movies.Find(id);
            if (movie == null)
            {
                return HttpNotFound();
            }

            // ✅ KIỂM TRA LẠI TRƯỚC KHI XÓA (DOUBLE CHECK)
            int soShowtime = db.Showtimes.Count(s => s.MovieId == id);
            int soBooking = db.Bookings.Count(b => b.Showtime.MovieId == id);

            if (soShowtime > 0 || soBooking > 0)
            {
                TempData["Error"] = $"❌ Không thể xóa! Phim \"{movie.MovieName}\" có {soShowtime} lịch chiếu và {soBooking} đơn đặt vé.";
                return RedirectToAction("Delete", new { id = id }); // Quay lại trang Delete để hiển thị lỗi
            }

            try
            {
                // 1. Xóa Movie_Genre (CASCADE tự động, nhưng làm rõ ràng)
                db.Database.ExecuteSqlCommand("DELETE FROM Movie_Genre WHERE MovieId = {0}", id);

                // 2. Xóa Movie (không còn ràng buộc nào)
                db.Movies.Remove(movie);
                db.SaveChanges();

                TempData["Success"] = $"✅ Đã xóa vĩnh viễn phim \"{movie.MovieName}\" thành công! (Phim sạch - chưa có lịch chiếu)";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "❌ Lỗi hệ thống: " + ex.Message;
            }

            return RedirectToAction("DanhSach");
        }

        // GET: Movies/DungChieu/5
        public ActionResult DungChieu(int? id)
        {
            var movie = db.Movies.Find(id);
            if (movie == null) return HttpNotFound();
            movie.IsActive = false;
            db.SaveChanges();
            TempData["Success"] = $"Đã dừng chiếu phim \"{movie.MovieName}\" (giữ lại dữ liệu lịch sử)";
            return RedirectToAction("DanhSach");
        }
        public ActionResult PhongChieu()
        {
            var listPhong = db.Rooms.OrderBy(r => r.RoomName).ToList();

            return View(listPhong);
        }

        public ActionResult SuatChieu()
        {
            var showtimes = db.Showtimes.Include(s => s.Movie).Include(s => s.Room).ToList();

            return View(showtimes);
        }
        public ActionResult KhachHang()
        {
            var customers = db.Customers
        .OrderByDescending(c => c.RegisterDate)
        .ToList();

            // Tính tổng chi tiêu cho TỪNG khách hàng
            var customerTotals = db.Bookings
                .Where(b => b.Status == "Đã thanh toán")
                .GroupBy(b => b.CustomerId)
                .Select(g => new
                {
                    CustomerId = g.Key,
                    TotalAmount = g.Sum(b => b.TotalAmount)
                })
                .ToDictionary(x => x.CustomerId, x => x.TotalAmount);

            // Gắn vào ViewBag để dùng trong View
            ViewBag.CustomerTotals = customerTotals;

            return View(customers);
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
