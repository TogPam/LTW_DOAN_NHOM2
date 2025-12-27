using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DoAnDatVeXemPhim.Models
{
    public class BookingCartItem
    {
        public string Id { get; set; } = Guid.NewGuid().ToString(); // Mã định danh duy nhất cho dòng này
        public int ShowtimeId { get; set; }
        public string MovieName { get; set; }
        public string RoomName { get; set; }
        public DateTime ShowDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public string PosterUrl { get; set; }
        public string SelectedSeats { get; set; }
        public decimal TicketPrice { get; set; }
    }
}