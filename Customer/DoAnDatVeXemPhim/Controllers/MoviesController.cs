using DoAnDatVeXemPhim.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace DoAnDatVeXemPhim.Controllers
{
    public class MoviesController : Controller
    {
        private CinemaBookingDBEntities db = new CinemaBookingDBEntities();

        
        public ActionResult Index(string searchString)
        {
            
            var movies = from m in db.Movies
                         select m;

            if (!String.IsNullOrEmpty(searchString))
            {
                
                movies = movies.Where(s => s.MovieName.Contains(searchString));
            }     
            return View(movies.ToList());
        }

        
        public ActionResult Index2(string searchString)
        {
            
            var movies = db.Movies.Where(m => m.IsActive == false);

            if (!String.IsNullOrEmpty(searchString))
            {
                movies = movies.Where(s => s.MovieName.Contains(searchString));
            }

            return View(movies.ToList());
        }

        public ActionResult Profile()
        {
            var customer = Session["customer"] as Customer;
            if (customer == null) return RedirectToAction("Login", "Home");

            var tickets = db.Tickets
                .Include("Booking")
                .Include("Booking.Showtime")
                .Include("Booking.Showtime.Movie")
                .Include("Seat")
                .Where(t => t.Booking.CustomerId == customer.CustomerId)
                .OrderByDescending(t => t.Booking.BookingDate)
                .ToList();

            var vm = new ProfileVM
            {
                FullName = customer.FullName,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber,
                Tickets = tickets,
                MemberLevel =  customer.Note
            };
            return View(vm);
        }

        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            
            var movie = db.Movies
                .Include(m => m.Showtimes)
                .Include(m => m.Genres)
                .FirstOrDefault(m => m.MovieId == id);

            if (movie == null) return HttpNotFound();

           
            movie.Showtimes = movie.Showtimes.Where(s => s.ShowDate >= DateTime.Today).OrderBy(s => s.ShowDate).ThenBy(s => s.StartTime).ToList();
            foreach (var show in movie.Showtimes)
            {
                int availableSeats = db.Seat_Showtime.Count(ss => ss.ShowtimeId == show.ShowtimeId && ss.Status == "Trống");
                show.IsSoldOut = (availableSeats == 0);
            }

 
            var genreIds = movie.Genres.Select(g => g.GenreId).ToList();

          
            var relatedMovies = db.Movies
                .Where(m => m.IsActive == true && m.MovieId != id)
                .Where(m => m.Genres.Any(g => genreIds.Contains(g.GenreId)))
                .OrderBy(r => Guid.NewGuid()) 
                .Take(6) // Lấy tối đa 6 phim
                .ToList();

            ViewBag.RelatedMovies = relatedMovies;
            // ------------------------------------------

            return View(movie);
        }

    
        public ActionResult SeatSelection(int id)
        {
            var showtime = db.Showtimes
                .Include(s => s.Movie)
                .Include(s => s.Room)
                .FirstOrDefault(s => s.ShowtimeId == id);

            if (showtime == null) return HttpNotFound();

            var seats = db.Seats.Where(s => s.RoomId == showtime.RoomId)
             .Select(s => new SeatView
             {
                 SeatId = s.SeatId,
                 SeatCode = s.SeatCode,
                 SeatType = s.SeatType,
                 IsBooked = db.Seat_Showtime.Any(ss => ss.SeatId == s.SeatId && ss.ShowtimeId == id && ss.Status == "Đã đặt")
             }).ToList();

            var model = new SeatSelectionVM
            {
                ShowtimeId = id,
                MovieName = showtime.Movie.MovieName,
                RoomName = showtime.Room.RoomName,
                Seats = seats
            };

            // ViewBag để hiển thị thông tin phụ
            ViewBag.ShowDate = showtime.ShowDate;
            ViewBag.MovieName = showtime.Movie.MovieName;
            ViewBag.StartTime = showtime.StartTime;
            ViewBag.RoomName = showtime.Room.RoomName;
            ViewBag.BasePrice = showtime.BasePrice;
            ViewBag.showtimeId = id;

            return View(model);
        }

        [HttpPost]
        public ActionResult AddToCart(int ShowtimeId, string SelectedSeats, decimal TotalPriceInput)
        {
            var showtime = db.Showtimes.Include(s => s.Movie).Include(s => s.Room)
                             .FirstOrDefault(s => s.ShowtimeId == ShowtimeId);
            if (showtime == null) return HttpNotFound();

            var cart = Session["Cart"] as List<BookingCartItem> ?? new List<BookingCartItem>();

            var newItem = new BookingCartItem
            {
                ShowtimeId = ShowtimeId,
                MovieName = showtime.Movie.MovieName,
                RoomName = showtime.Room.RoomName,
                ShowDate = showtime.ShowDate,
                StartTime = showtime.StartTime,
                PosterUrl = showtime.Movie.PosterUrl,
                SelectedSeats = SelectedSeats,
                TicketPrice = TotalPriceInput
            };

            cart.Add(newItem);
            Session["Cart"] = cart;

            return RedirectToAction("Cart");
        }

        public ActionResult Cart()
        {
            var cart = Session["Cart"] as List<BookingCartItem> ?? new List<BookingCartItem>();
            return View(cart);
        }


        [HttpPost]
        public ActionResult RemoveFromCart(string id)
        {
            var cart = Session["Cart"] as List<BookingCartItem>;
            if (cart != null)
            {
                var item = cart.FirstOrDefault(x => x.Id == id);
                if (item != null)
                {
                    cart.Remove(item);
                    Session["Cart"] = cart;
                }
            }
            return RedirectToAction("Cart");
        }


        [HttpPost]
        public ActionResult Payment(List<string> selectedIds)
        {
            var customer = Session["customer"] as Customer;
            if (customer == null) return RedirectToAction("Login", "Home");

            if (selectedIds == null || !selectedIds.Any()) return RedirectToAction("Cart");

            var cart = Session["Cart"] as List<BookingCartItem>;
            if (cart == null) return RedirectToAction("Index");

            var selectedItems = cart.Where(x => selectedIds.Contains(x.Id)).ToList();
            if (!selectedItems.Any()) return RedirectToAction("Cart");

            decimal totalTicketPrice = selectedItems.Sum(x => x.TicketPrice);
            decimal serviceFee = 5000; 
            decimal finalTotal = totalTicketPrice + serviceFee;

            var vm = new PayMentVM
            {
                
                MovieName = string.Join(", ", selectedItems.Select(s => s.MovieName).Distinct()),
                RoomName = string.Join(", ", selectedItems.Select(s => s.RoomName).Distinct()),
                
                PosterUrl = selectedItems.FirstOrDefault()?.PosterUrl,

             
                SeatNames = selectedItems.SelectMany(s => s.SelectedSeats.Split(',')).ToList(),

                CinemaName = "Cineplex Thủ Đức",
                ShowDate = DateTime.Now,
                StartTime = DateTime.Now.TimeOfDay,

                UserName = customer.FullName,
                PhoneNumber = customer.PhoneNumber,

                TicketAmount = totalTicketPrice,
                ServiceFee = serviceFee,
                TotalAmount = finalTotal,

        
                SelectedIdsStr = string.Join(",", selectedIds)
            };

            return View(vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmPayment(string SelectedIdsStr, decimal TotalAmount, string paymentMethod)
        {
            var customer = Session["customer"] as Customer;
            if (customer == null) return RedirectToAction("Login", "Home");

            if (string.IsNullOrEmpty(SelectedIdsStr)) return RedirectToAction("Cart");

            
            string methodDisplay = "Thanh toán QR"; // Mặc định
            if (paymentMethod == "ewallet")
                methodDisplay = "Ví điện tử (Momo/ZaloPay)";
            else if (paymentMethod == "bankcard")
                methodDisplay = "Chuyển khoản Ngân hàng";

            var selectedIdList = SelectedIdsStr.Split(',').ToList();
            var cart = Session["Cart"] as List<BookingCartItem>;
            var itemsToBook = cart.Where(x => selectedIdList.Contains(x.Id)).ToList();

            decimal totalServiceFee = 5000;
            decimal feePerBooking = totalServiceFee / itemsToBook.Count;
            string sharedTransactionId = "VNQR-" + DateTime.Now.Ticks.ToString();
            List<int> createdIds = new List<int>();

            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    foreach (var item in itemsToBook)
                    {
                        decimal thisBookingTotal = item.TicketPrice + feePerBooking;

                        
                        var booking = new Booking
                        {
                            CustomerId = customer.CustomerId,
                            ShowtimeId = item.ShowtimeId,
                            BookingDate = DateTime.Now,
                            TotalAmount = thisBookingTotal,
                            Status = "Đã thanh toán",
                            BookingCode = "ORD-" + DateTime.Now.Ticks.ToString().Substring(12)
                        };
                        db.Bookings.Add(booking);
                        db.SaveChanges();
                        createdIds.Add(booking.BookingId);

                        
                        var seatCodes = item.SelectedSeats.Split(',').ToList();
                        decimal pricePerSeat = item.TicketPrice / seatCodes.Count;

                        foreach (var code in seatCodes)
                        {
                            var seat = db.Seats.FirstOrDefault(s => s.SeatCode == code.Trim() && s.Room.Showtimes.Any(st => st.ShowtimeId == item.ShowtimeId));
                            if (seat != null)
                            {
                                db.Tickets.Add(new Ticket { BookingId = booking.BookingId, SeatId = seat.SeatId, Price = pricePerSeat });
                                var seatStatus = db.Seat_Showtime.FirstOrDefault(ss => ss.ShowtimeId == item.ShowtimeId && ss.SeatId == seat.SeatId);
                                if (seatStatus == null) db.Seat_Showtime.Add(new Seat_Showtime { ShowtimeId = item.ShowtimeId, SeatId = seat.SeatId, Status = "Đã đặt" });
                                else seatStatus.Status = "Đã đặt";
                            }
                        }
                        db.SaveChanges();

                       
                        db.Payments.Add(new Payment
                        {
                            BookingId = booking.BookingId,
                            PaymentMethod = methodDisplay, 
                            Amount = thisBookingTotal,
                            PaymentDate = DateTime.Now,
                            Status = "Thành công",
                            TransactionId = sharedTransactionId
                        });
                        db.SaveChanges();
                    }

                    transaction.Commit();
                    cart.RemoveAll(x => selectedIdList.Contains(x.Id));
                    Session["Cart"] = cart;

                    string idsParam = string.Join(",", createdIds);
                    return RedirectToAction("BookingSuccess", new { ids = idsParam });
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return Content("Lỗi: " + ex.Message);
                }
            }
        }


        public ActionResult BookingSuccess(string ids)
        {
            if (string.IsNullOrEmpty(ids)) return RedirectToAction("Index");

            
            var idList = ids.Split(',').Select(int.Parse).ToList();

            
            var bookings = db.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Showtime)
                .Include(b => b.Showtime.Movie)
                .Include(b => b.Tickets)
                .Include("Tickets.Seat")
                .Where(b => idList.Contains(b.BookingId))
                .ToList();

            if (!bookings.Any()) return HttpNotFound();

            // Tạo danh sách ViewModel
            var vmList = new List<SusseccPaymentVM>();

            foreach (var b in bookings)
            {
                var seatList = b.Tickets.Select(t => t.Seat.SeatCode).ToList();

                vmList.Add(new SusseccPaymentVM
                {
                    CustomerName = b.Customer.FullName,
                    MovieName = b.Showtime.Movie.MovieName,
                    TicketCode = b.BookingCode,
                    SeatNames = string.Join(", ", seatList),
                    TotalAmount = b.TotalAmount
                });
            }

            
            return View(vmList);
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}