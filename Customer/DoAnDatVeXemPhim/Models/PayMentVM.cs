using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DoAnDatVeXemPhim.Models
{
    public class PayMentVM
    {
        public int ShowtimeId { get; set; }
        public string MovieName { get; set; }
        public string PosterUrl { get; set; }

        public string CinemaName { get; set; }
        public string RoomName { get; set; }

        public DateTime ShowDate { get; set; }
        public TimeSpan StartTime { get; set; }

        public List<string> SeatNames { get; set; }

        public decimal TotalPrice { get; set; }


        public decimal TicketAmount { get; set; } // Tiền vé (lấy từ bên chọn ghế sang)
        public decimal ServiceFee { get; set; }   // Phí dịch vụ
        public decimal TotalAmount { get; set; }  // Tổng tiền phải trả (Vé + Phí)

        public string UserName { get; set; }   // Tên khách
        public string PhoneNumber { get; set; } // SĐT
        public string SelectedIdsStr { get; set; } // Lưu danh sách ID các vé cần thanh toán
    }
}