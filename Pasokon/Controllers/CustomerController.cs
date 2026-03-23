using LaptopSales13.Models;
using LaptopSales13.Others;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LaptopSales13.Controllers
{
    public class CustomerController : Controller
    {
        PasokonEntities db = new PasokonEntities();

        // GET: Customer
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult MyProfile()
        {
            return View();
        }

        public ActionResult EditProfile()
        {
            var u = Session["idUser"] as LaptopSales13.Models.Account;
            Account a = db.Accounts.FirstOrDefault(s => s.AccountID == u.AccountID);
            return View(a);
        }

        [HttpPost]
        public ActionResult EditProfile(string firstName, string lastName, string phone, string email, string address)
        {
            // 1. Lấy thông tin user hiện tại (ví dụ từ Session)
            var userSession = (LaptopSales13.Models.Account)Session["idUser"];
            if (userSession == null) return View();

            // 2. Tìm user đó trong Database
            var userInDb = db.Accounts.FirstOrDefault(x => x.AccountID == userSession.AccountID);

            if (userInDb != null)
            {
                // 3. Cập nhật các thông tin mới
                userInDb.FirstName = firstName;
                userInDb.LastName = lastName;
                userInDb.PhoneNumber = phone;
                userInDb.Email = email;
                userInDb.Address = address;

                // 4. Lưu vào Database
                db.SaveChanges();

                // 5. Cập nhật lại Session để hiển thị thông tin mới ngay lập tức
                Session["idUser"] = userInDb;
            }

            // 6. Quay lại trang hồ sơ
            return RedirectToAction("MyProfile");
        }
    }
}