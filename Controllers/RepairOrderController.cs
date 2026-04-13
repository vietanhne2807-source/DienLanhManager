using Microsoft.AspNetCore.Mvc;
using DienLanhManager.Models;
using System.Collections.Generic;

namespace DienLanhManager.Controllers
{
    public class RepairOrderController : Controller
    {
        // Tạm thời dùng List ảo lưu vào RAM, sau này cậu nối DB thật sau
        private static List<RepairOrder> orders = new List<RepairOrder>();

        // GET: Mở form cho khách điền
        public IActionResult Create()
        {
            return View();
        }

        // POST: Xử lý khi khách bấm nút "Gọi thợ"
        [HttpPost]
        public IActionResult Create(RepairOrder order)
        {
            if (ModelState.IsValid)
            {
                order.Id = orders.Count + 1;
                orders.Add(order);
                // Đặt xong thì ném về trang danh sách để xem
                return RedirectToAction("Index");
            }
            return View(order);
        }

        // GET: Hiển thị danh sách đơn cho Admin/Thợ
        public IActionResult Index()
        {
            return View(orders);
        }
    }
}