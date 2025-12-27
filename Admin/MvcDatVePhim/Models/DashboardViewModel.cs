using System;
using System.Collections.Generic;
using MvcDatVePhim.Models; // Để sử dụng entity Ticket và các navigation properties

namespace MvcDatVePhim.Models
{
    public class DashboardViewModel
    {
        // ============================================
        // THÔNG TIN THÁNG/NĂM ĐANG XEM (DÙNG CHO ĐIỀU HƯỚNG VÀ HIỂN THỊ)
        // ============================================
        public int ThangHienTai { get; set; }
        public int NamHienTai { get; set; }

        // Cho phép chuyển sang tháng sau hay không (không cho vượt quá tháng hiện tại)
        public bool CoTheTien { get; set; }

        // ============================================
        // THỐNG KÊ TỔNG QUAN THÁNG ĐANG XEM
        // ============================================
        public decimal DoanhThuHomNay { get; set; }       // Thực tế là doanh thu của tháng đang xem
        public int SoVeBanRa { get; set; }                // Tổng số vé bán trong tháng
        public int SoPhimDangChieu { get; set; }          // Số phim đang chiếu (IsActive = true)
        public int SoKhachHangMoi { get; set; }           // Số khách hàng đăng ký mới trong tháng

        // ============================================
        // TỶ LỆ TĂNG/GIẢM SO VỚI THÁNG TRƯỚC
        // ============================================
        public decimal TyLeDoanhThu { get; set; }         // % tăng/giảm doanh thu
        public decimal TyLeVeBan { get; set; }            // % tăng/giảm số vé bán ra

        // ============================================
        // DỮ LIỆU BIỂU ĐỒ DOANH THU THEO 12 THÁNG TRONG NĂM
        // ============================================
        public List<string> DanhSachThang { get; set; } = new List<string>();
        public List<decimal> DoanhThuTheoThang { get; set; } = new List<decimal>();

        // ============================================
        // DỮ LIỆU BIỂU ĐỒ SỐ VÉ BÁN RA THEO NGÀY TRONG THÁNG ĐANG XEM
        // ============================================
        public List<string> DanhSachNhan { get; set; } = new List<string>();     // "01/12", "02/12", ...
        public List<int> DuLieuVeTheoNgay { get; set; } = new List<int>();       // Số vé từng ngày

        // ============================================
        // DANH SÁCH TẤT CẢ CÁC VÉ TRONG THÁNG ĐANG XEM (CHO BẢNG CUỐI TRANG)
        // ============================================
        public List<Ticket> DanhSachVeGanDay { get; set; } = new List<Ticket>();
    }
}