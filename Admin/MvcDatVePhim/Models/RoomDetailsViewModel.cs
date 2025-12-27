using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MvcDatVePhim.Models
{
    public class RoomDetailsViewModel
    {
        public int RoomId { get; set; }
        public string RoomName { get; set; }
        public int TotalSeats { get; set; }
        public string Status { get; set; }

        // Danh sách ghế thuộc phòng này
        public List<Seat> Seats { get; set; } = new List<Seat>();
    }
}