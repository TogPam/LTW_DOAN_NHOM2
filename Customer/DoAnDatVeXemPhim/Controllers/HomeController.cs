using DoAnDatVeXemPhim.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DoAnDatVeXemPhim.Controllers
{
    public class HomeController : Controller
    {
        private CinemaBookingDBEntities db = new CinemaBookingDBEntities();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string Username, string PasswordHash)
        {
            // 1️⃣ Kiểm tra USER (Admin / Staff)
            var user = db.Users
                .FirstOrDefault(u => u.Username == Username && u.PasswordHash == PasswordHash);

            if (user != null)
            {
                Session["admin"] = user;

                // Phân quyền
                if (user.Role == "Admin")
                    return RedirectToAction("Index", "Admin");

                // Staff (nếu có)
                return RedirectToAction("Index", "Admin" +
                    "");
            }

            // 2️⃣ Kiểm tra CUSTOMER
            var customer = db.Customers
                .FirstOrDefault(c => c.Username == Username && c.PasswordHash == PasswordHash);

            if (customer != null)
            {

                Session["customer"] = customer;

                Session["CustomerId"] = customer.CustomerId;

              
                Session["FullName"] = customer.FullName;

                return RedirectToAction("Index", "Movies");
            }

            // 3️⃣ Không tồn tại
            ViewBag.Error = "Tài khoản hoặc mật khẩu không đúng";
            return View();
        }


        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Register(DoAnDatVeXemPhim.Models.Customer model, string ConfirmPassword)
        {
            if (model.PasswordHash != ConfirmPassword)
            {
                ViewBag.Error = "Mật khẩu không khớp";
                return View(model);
            }

            // 2️⃣ Check trùng
            bool exists = db.Customers.Any(c =>
                c.Email == model.Email ||
                c.Username == model.Username ||
                c.PhoneNumber == model.PhoneNumber);

            if (exists)
            {
                ViewBag.Error = "Email, Username hoặc SĐT đã tồn tại";
                return View(model);
            }

            // 3️⃣ Tạo Customer
            Customer customer = new Customer
            {
                FullName = model.FullName,
                Email = model.Username, // Vì email chung với tên đăng nhập cho nó bằng luôn
                PhoneNumber = model.PhoneNumber,
                Username = model.Username,
                PasswordHash = model.PasswordHash, 
                RegisterDate = DateTime.Now
            };

            // 4️⃣ Lưu DB
            db.Customers.Add(customer);
            db.SaveChanges();

            // 5️⃣ Quay về login
            return RedirectToAction("Login");
        }

        [ChildActionOnly] // Chỉ được gọi từ View, không thể truy cập qua URL
        public ActionResult GetMenu()
        {
            // Lấy danh sách menu đang hoạt động (IsActive = true)
            // Sắp xếp theo thứ tự hiển thị
            var menuList = db.NavigationMenus
                .Where(m => m.IsActive == true)
                .OrderBy(m => m.DisplayOrder)
                .ToList();

            return PartialView("_MainMenu", menuList);
        }

        public ActionResult Logout()
        {
            // 1. Xóa session lưu thông tin khách hàng
            Session["customer"] = null;

            // 2. (Tùy chọn) Xóa sạch toàn bộ session để an toàn bảo mật
            Session.Clear();
            Session.Abandon();

            // 3. Chuyển hướng về Trang chủ
            return RedirectToAction("Login", "Home");
        }

    }
}