using LaptopSales13.Models;
using PagedList;
using System;
using System.Data.Entity;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Rotativa;

namespace LaptopSales13.Controllers
{
    public class OrderController : Controller
    {
        PasokonEntities db = new PasokonEntities();

        // GET: Order
        public ActionResult Index(int? page)
        {
            var pageNumber = page ?? 1;
            var pageSize = 5;
            var u = Session["idUser"] as LaptopSales13.Models.Account;
            var orderList = db.Orders.Where(s => s.Customer.AccountID == u.AccountID).OrderBy(x => x.OrderID).ToPagedList(pageNumber, pageSize);

            return View(orderList);
        }

        //Export PDf Invoice
        public ActionResult ExportOrder(int id)
        {
            // 1. Lấy dữ liệu chi tiết đơn hàng
            var details = db.OrderDetails
                            .Include(d => d.Product)
                            .Include(d => d.Order)
                            .Where(d => d.OrderID == id)
                            .ToList();

            if (details == null || !details.Any())
            {
                return HttpNotFound();
            }

            // 2. Trả về View dưới dạng PDF
            // Lưu ý: Tên View "ExportOrder" phải khớp với tên file .cshtml bạn đã tạo
            return new ViewAsPdf("ExportOrder", details)
            {
                FileName = "HoaDon_" + id + ".pdf",
                PageSize = Rotativa.Options.Size.A4,
                PageOrientation = Rotativa.Options.Orientation.Portrait,
                PageMargins = new Rotativa.Options.Margins(10, 10, 10, 10)
            };
        }

        // GET: Order/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
             
            //int tam = (int)db.spOrderTotal(5).FirstOrDefault().Value;
            //ViewBag.Total = tam;

            List<OrderDetail> order = db.OrderDetails.Where(s=>s.OrderID == id).ToList();
            
            if (order == null)
            {
                return HttpNotFound();
            }
            return View(order);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }
            
            Order o = db.Orders.FirstOrDefault(s=>s.OrderID == id);
            try
            {
                db.Orders.Remove(o);
                db.SaveChanges();
                return View("Index");
            }
            catch
            {
                return View();
            }
            
        }
    }
}