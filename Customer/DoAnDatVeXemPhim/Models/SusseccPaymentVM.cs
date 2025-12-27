using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DoAnDatVeXemPhim.Models
{
    public class SusseccPaymentVM
    {
        public string CustomerName { get; set; }
        public string MovieName { get; set; }
        public string TicketCode { get; set; }
        public string SeatNames { get; set; }
        public decimal TotalAmount { get; set; }
    }
}