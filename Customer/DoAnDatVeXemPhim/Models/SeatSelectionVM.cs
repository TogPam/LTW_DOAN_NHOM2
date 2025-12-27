using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DoAnDatVeXemPhim.Models
{
    public class SeatSelectionVM
    {
        public int ShowtimeId { get; set; }
        public string MovieName { get; set; }
        public string RoomName { get; set; }
        public List<SeatView> Seats { get; set; }
    }
}