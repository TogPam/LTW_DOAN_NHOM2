using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DoAnDatVeXemPhim.Models
{
    public class SeatView
    {
        public int SeatId { get; set; }
        public string SeatCode { get; set; }
        public bool IsBooked { get; set; }
        public string SeatType { get; set; }
    }
}