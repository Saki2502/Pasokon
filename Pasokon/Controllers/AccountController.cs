using LaptopSales13.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Scrypt;
using System.Security.Cryptography;
using System.Text;
using LaptopSales13.Others;
using System.Data.Entity.Core.Objects;
using System.Data.SqlClient;

namespace LaptopSales13.Controllers
{
    public class AccountController : Controller
    {
        PasokonEntities db = new PasokonEntities();

        // GET: User
        public ActionResult Index()
        {
            return View();
        }

        //Get: Đăng ký
        public ActionResult Register()
        {
            return View();
        }

        // Post: Đăng ký
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel r)
        {
            if (ModelState.IsValid)
            {
                var checkUser = db.Accounts.FirstOrDefault(x => x.UserName == r.Username);
                if (checkUser != null)
                {
                    ViewBag.error = "Username đã tồn tại!";
                    return View();
                }
                else
                {
                    Account account = new Account();
                    account.UserName = r.Username;
                    account.Password = Util.GetMD5(r.Password);
                    account.Email = r.Email;
                    account.Role = "customer";
                    db.Configuration.ValidateOnSaveEnabled = false;
                    // Thêm người dùng  mới
                    db.Accounts.Add(account);
                    // Lưu lại vào cơ sở dữ liệu
                    db.SaveChanges();
                    // Thông báo
                    ViewBag.error = "Đăng ký thành công! Vui lòng đăng nhập tài khoản";
                    // Trả về trang đăng nhập
                    return RedirectToAction("LogIn");
                }
            }
            return View();
        }

        // Get: Account/LogIn
        public ActionResult LogIn()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LogIn(LoginViewModel l)
        {
            if (ModelState.IsValid)
            {
                string userName = l.Username.ToString();
                var password = GetMD5(l.Password);

                var islogin = db.Accounts.SingleOrDefault(x => x.UserName.Equals(userName) && x.Password.Equals(password));

                if (islogin != null)
                {
                    Session["idUser"] = islogin.AccountID;
                    if (userName == "admin")
                    {
                        Session["idUser"] = islogin;
                        return RedirectToAction("Index", "Admin/Home");
                    }
                    else
                    {
                        Session["idUser"] = islogin;
                        return RedirectToAction("Index", "Home");
                    }
                }
                else
                {
                    //int result = db.spCheckLogin(username: userName, password: password);


                    ViewBag.Fail = "Đăng nhập thất bại";
                    //return RedirectToAction("LogIn");
                }
            }
            return View();
        }

        // Đăng xuất
        public ActionResult LogOut()
        {
            //Session.Clear();//remove session
            Session["idUser"] = null;
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public ActionResult ResetPassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ResetPassword(string userName, string email, string newPassword)
        {
            // Tìm tài khoản khớp Tên TK và Email 
            var user = db.Accounts.FirstOrDefault(a => a.UserName == userName && a.Email == email);

            if (user != null)
            {
                // Cập nhật mật khẩu trực tiếp
                user.Password = Util.GetMD5(newPassword);
                // Đánh dấu thực thể đã thay đổi và lưu vào DB
                db.Entry(user).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();

                TempData["Message"] = "Mật khẩu đã được đổi thành công!";
                return View("ResetPassword");
            }
            else
            {
                TempData["Error"] = "Thông tin Tên tài khoản hoặc Email không chính xác!";
                return View("ResetPassword");
            }
        }

        //hàm hash password MD5
        public static string GetMD5(string str)
        {
            MD5 md5 = new MD5CryptoServiceProvider();
            byte[] fromData = Encoding.UTF8.GetBytes(str);
            byte[] targetData = md5.ComputeHash(fromData);
            string byte2String = null;

            for (int i = 0; i < targetData.Length; i++)
            {
                byte2String += targetData[i].ToString("x2");

            }
            return byte2String;
        }
    }
}