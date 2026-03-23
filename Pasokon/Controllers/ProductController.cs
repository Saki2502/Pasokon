using LaptopSales13.Models;
using PagedList;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace LaptopSales13.Controllers
{
    public class ProductController : Controller
    {
        PasokonEntities db = new PasokonEntities();

        public ActionResult Index()
        {
            return View();
        }

        public PartialViewResult ProductListPartial(int? page, int? category, string sort, string fbrand, string fprice)
        {
            // 1. Khởi tạo truy vấn ban đầu (chưa thực thi xuống DB)
            var products = db.Products.AsQueryable();

            // 2. Luôn lấy danh sách thương hiệu theo Category để hiển thị dropdown (dù có lọc hay không)
            if (category != null)
            {
                ViewBag.category = category;
                var brands = db.Products
                               .Where(s => s.CategoryID == category)
                               .Select(s => s.Brand.BrandName)
                               .Distinct()
                               .ToList();
                ViewBag.BrandName = brands;

                // Lấy tên danh mục hiển thị
                var cateName = db.Categories.FirstOrDefault(s => s.CategoryID == category)?.CategoryName;
                ViewBag.CateName = cateName;

                // Lọc theo Category
                products = products.Where(x => x.CategoryID == category);
            }
            else
            {
                // Nếu không có category, lấy toàn bộ thương hiệu hiện có
                ViewBag.BrandName = db.Products.Select(s => s.Brand.BrandName).Distinct().ToList();
            }

            // 3. Lọc theo Thương hiệu (fbrand)
            if (!string.IsNullOrEmpty(fbrand))
            {
                ViewBag.fbrand = fbrand;
                products = products.Where(x => x.Brand.BrandName == fbrand);
            }

            // 4. Lọc theo Khoảng giá (fprice)
            if (!string.IsNullOrEmpty(fprice))
            {
                ViewBag.fprice = fprice;
                if (fprice == "Dưới 15 triệu")
                    products = products.Where(x => x.Price < 15000000);
                else if (fprice == "Từ 15 - 25 triệu")
                    products = products.Where(x => x.Price >= 15000000 && x.Price <= 25000000);
                else if (fprice == "Trên 25 triệu")
                    products = products.Where(x => x.Price > 25000000);
            }

            // 5. Xử lý Sắp xếp (sort)
            ViewBag.sort = sort;
            switch (sort)
            {
                case "Giá giảm dần":
                    products = products.OrderByDescending(x => x.Price);
                    break;
                case "Giá tăng dần":
                    products = products.OrderBy(x => x.Price);
                    break;
                case "Tên A-Z":
                    products = products.OrderBy(x => x.ProductName);
                    break;
                default:
                    products = products.OrderByDescending(x => x.ProductID);
                    break;
            }

            // 6. Phân trang MỘT LẦN DUY NHẤT ở cuối
            int pageSize = 20;
            int pageNumber = (page ?? 1);
            var result = products.ToPagedList(pageNumber, pageSize);

            return PartialView(result);
        }

        // GET: Product/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }
    }
}
