using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using MvcDatVePhim.Models;

namespace MvcDatVePhim.Controllers
{
    public class CustomersController : Controller
    {
        private CinemaBookingDBEntities db = new CinemaBookingDBEntities();

        // GET: Customers - Danh sách khách hàng
        public ActionResult Index()
        {
            var customers = db.Customers.OrderByDescending(c => c.RegisterDate).ToList();
            return View(customers);
        }

        // GET: Customers/Details/5 - Xem lịch sử đặt vé
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var customer = db.Customers
                .Include(c => c.Bookings.Select(b => b.Showtime.Movie))
                .Include(c => c.Bookings.Select(b => b.Tickets))
                .FirstOrDefault(c => c.CustomerId == id);

            if (customer == null) return HttpNotFound();

            ViewBag.TotalSpent = customer.Bookings
                .Where(b => b.Status == "Đã thanh toán")
                .Sum(b => (decimal?)b.TotalAmount) ?? 0;

            return View(customer);
        }

        // POST: Customers/CancelTicket
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CancelTicket(int ticketId, int customerId, string returnUrl)
        {
            var ticket = db.Tickets
                .Include(t => t.Booking)
                .Include(t => t.Booking.Showtime)
                .Include(t => t.Booking.Showtime.Movie)
                .Include(t => t.Seat)
                .FirstOrDefault(t => t.TicketId == ticketId && t.Booking.CustomerId == customerId);

            if (ticket == null)
            {
                TempData["Error"] = "Không tìm thấy vé để hủy.";
                return Redirect(returnUrl ?? Url.Action("Details", new { id = customerId }));
            }

            if (ticket.Booking.Status != "Đã thanh toán")
            {
                TempData["Error"] = "Chỉ có thể hủy vé đã thanh toán.";
                return Redirect(returnUrl ?? Url.Action("Details", new { id = customerId }));
            }

            // ✅ VÍ DỤ 4: Tính thời gian đầy đủ của suất chiếu (ngày + giờ)
            DateTime showtimeFull = ticket.Booking.Showtime.ShowDate.Date
                .Add(ticket.Booking.Showtime.StartTime);

            // Nếu hiện tại >= giờ chiếu → phim đã bắt đầu hoặc đã chiếu xong → KHÔNG CHO HỦY
            if (DateTime.Now >= showtimeFull)
            {
                TempData["Error"] = "Không thể hủy vé vì suất chiếu đã bắt đầu hoặc đã kết thúc.";
                return Redirect(returnUrl ?? Url.Action("Details", new { id = customerId }));
            }

            // Nếu qua được kiểm tra → CHO PHÉP HỦY (dù chỉ còn 1 phút cũng được)
            try
            {
                decimal refundAmount = ticket.Price;

                var booking = ticket.Booking;
                booking.Status = "Đã hủy (hoàn tiền)";
                // booking.TotalAmount = 0; // hoặc giữ nguyên để lưu lịch sử

                // Giải phóng ghế
                var seatShowtime = db.Seat_Showtime
                    .FirstOrDefault(ss => ss.ShowtimeId == booking.ShowtimeId && ss.SeatId == ticket.SeatId);
                if (seatShowtime != null)
                    seatShowtime.Status = "Trống";

                // Tạo voucher trong Note
                var customer = db.Customers.Find(customerId);
                string voucherNote = $"Voucher: {refundAmount:N0}đ (hủy vé phim '{booking.Showtime.Movie.MovieName}' - suất {booking.Showtime.StartTime} ngày {booking.Showtime.ShowDate:dd/MM/yyyy} - {DateTime.Now:dd/MM/yyyy HH:mm})";

                if (string.IsNullOrEmpty(customer.Note) || customer.Note == "Trống")
                    customer.Note = voucherNote;
                else
                    customer.Note += " | " + voucherNote;

                db.SaveChanges();

                TempData["Success"] = $"Thu hồi vé thành công! Đã hoàn voucher {refundAmount:N0}đ cho khách.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khi thu hồi vé: " + ex.Message;
            }

            return Redirect(returnUrl ?? Url.Action("Details", new { id = customerId }));
        }

        // GET: Customers/Edit/5 - Hiển thị form sửa thông tin khách hàng
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Customer customer = db.Customers.Find(id);
            if (customer == null)
            {
                return HttpNotFound();
            }

            return View(customer);
        }

        // POST: Customers/Edit/5 - Lưu thông tin đã sửa
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "CustomerId,FullName,Email,PhoneNumber,Username,Note")] Customer customer)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    db.Entry(customer).State = EntityState.Modified;

                    // Không cho phép sửa PasswordHash ở đây (nếu muốn đổi mật khẩu thì làm riêng)
                    // Nếu cần đổi mật khẩu, tạo action riêng với xác nhận mật khẩu cũ/mới

                    db.SaveChanges();

                    TempData["Success"] = $"Đã cập nhật thông tin khách hàng \"{customer.FullName}\" thành công!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Lỗi khi cập nhật: " + ex.Message;
                }
            }

            // Nếu có lỗi validation, trả lại view với dữ liệu đã nhập
            return View(customer);
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}