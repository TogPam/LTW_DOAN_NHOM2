using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using MvcDatVePhim.Models;

namespace MvcDatVePhim.Controllers
{
    public class ShowtimesController : Controller
    {
        private CinemaBookingDBEntities db = new CinemaBookingDBEntities();

        // GET: Showtimes
        public ActionResult Index()
        {
            var showtimes = db.Showtimes.Include(s => s.Movie).Include(s => s.Room);
            return View(showtimes.ToList());
        }

        // GET: Showtimes/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Showtime showtime = db.Showtimes.Find(id);
            if (showtime == null)
            {
                return HttpNotFound();
            }
            return View(showtime);
        }

        // GET: Showtimes/Create
        public ActionResult Create()
        {
            ViewBag.MovieId = new SelectList(db.Movies, "MovieId", "MovieName");
            ViewBag.RoomId = new SelectList(db.Rooms, "RoomId", "RoomName");
            return View();
        }

        // POST: Showtimes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ShowtimeId,MovieId,RoomId,ShowDate,StartTime,EndTime,BasePrice")] Showtime showtime)
        {
            if (ModelState.IsValid)
            {
                // 1️⃣ Lưu Showtime
                db.Showtimes.Add(showtime);
                db.SaveChanges(); // => Có ShowtimeId

                // 2️⃣ Lấy danh sách ghế theo phòng
                var seats = db.Seats
                              .Where(s => s.RoomId == showtime.RoomId)
                              .ToList();

                // 3️⃣ Tạo Seat_Showtime với trạng thái "Trống"
                foreach (var seat in seats)
                {
                    db.Seat_Showtime.Add(new Seat_Showtime
                    {
                        ShowtimeId = showtime.ShowtimeId,
                        SeatId = seat.SeatId,
                        Status = "Trống"
                    });
                }

                // 4️⃣ Lưu ghế
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.MovieId = new SelectList(db.Movies, "MovieId", "MovieName", showtime.MovieId);
            ViewBag.RoomId = new SelectList(db.Rooms, "RoomId", "RoomName", showtime.RoomId);
            return View(showtime);
        }


        // GET: Showtimes/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Showtime showtime = db.Showtimes.Find(id);
            if (showtime == null)
            {
                return HttpNotFound();
            }
            ViewBag.MovieId = new SelectList(db.Movies, "MovieId", "MovieName", showtime.MovieId);
            ViewBag.RoomId = new SelectList(db.Rooms, "RoomId", "RoomName", showtime.RoomId);
            return View(showtime);
        }

        // POST: Showtimes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ShowtimeId,MovieId,RoomId,ShowDate,StartTime,EndTime,BasePrice")] Showtime showtime)
        {
            if (ModelState.IsValid)
            {
                db.Entry(showtime).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.MovieId = new SelectList(db.Movies, "MovieId", "MovieName", showtime.MovieId);
            ViewBag.RoomId = new SelectList(db.Rooms, "RoomId", "RoomName", showtime.RoomId);
            return View(showtime);
        }

        // GET: Showtimes/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Showtime showtime = db.Showtimes.Find(id);
            if (showtime == null)
            {
                return HttpNotFound();
            }
            return View(showtime);
        }

        // POST: Showtimes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Showtime showtime = db.Showtimes.Find(id);
            db.Showtimes.Remove(showtime);
            db.SaveChanges();
            return RedirectToAction("Index");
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
