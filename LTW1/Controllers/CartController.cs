
using LTW1.Extensions;
using LTW1.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LTW1.Controllers
{
    public class CartController : Controller
    {
        private readonly PrdContext _context;

        public CartController(PrdContext context)
        {
            _context = context;
        }

        private List<CartItem> GetCart()
        {
            var cart = HttpContext.Session
                .GetObjectFromJson<List<CartItem>>("Cart");

            if (cart == null)
            {
                cart = new List<CartItem>();
            }

            return cart;
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session
                .SetObjectAsJson("Cart", cart);
        }

        // Hiển thị giỏ hàng
        public IActionResult Index()
        {
            return View(GetCart());
        }

        // Thêm vào giỏ
        public IActionResult AddToCart(int id)
        {
            var product = _context.P1s
                .FirstOrDefault(x => x.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            var cart = GetCart();

            var item = cart.FirstOrDefault(x => x.ProductId == id);

            if (item == null)
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name ?? "",
                    Price = product.Price ?? 0,
                    Image = product.Image ?? "",
                    Quantity = 1
                });
            }
            else
            {
                item.Quantity++;
            }

            SaveCart(cart);

            return RedirectToAction("Index");
        }
        // Cập nhật số lượng
        [HttpPost]
        public IActionResult UpdateQuantity(
            int productId,
            int quantity)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x =>
                x.ProductId == productId);

            if (item != null)
            {
                item.Quantity = quantity;

                if (item.Quantity <= 0)
                {
                    cart.Remove(item);
                }
            }

            SaveCart(cart);

            return RedirectToAction("Index");
        }

        // Xóa sản phẩm
        public IActionResult Remove(int productId)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x =>
                x.ProductId == productId);

            if (item != null)
            {
                cart.Remove(item);
            }

            SaveCart(cart);

            return RedirectToAction("Index");
        }

        // Xóa toàn bộ giỏ hàng
        public IActionResult Clear()
        {
            HttpContext.Session.Remove("Cart");

            return RedirectToAction("Index");
        }

        // Thanh toán
        public IActionResult Checkout()
        {
            var cart = GetCart();

            if (!cart.Any())
            {
                TempData["CartMessage"] = "Giỏ hàng đang trống";
                return RedirectToAction("Index");
            }

            return View(cart);
        }

        // Xử lý thanh toán
        [HttpPost]
        public IActionResult Checkout(
            string customerName,
            string phone,
            string address,
            string? note)
        {
            var cart = GetCart();

            if (!cart.Any())
            {
                TempData["CartMessage"] = "Giỏ hàng đang trống";
                return RedirectToAction("Index");
            }

            int? userId = null;

            if (User.Identity != null &&
                User.Identity.IsAuthenticated)
            {
                var userClaim = User.FindFirst("UserId");

                if (userClaim != null)
                {
                    userId = int.Parse(userClaim.Value);
                }
            }

            var order = new Order
            {
                UserId = userId,
                CustomerName = customerName,
                Phone = phone,
                Address = address,
                Note = note,
                OrderDate = DateTime.Now,
                TotalAmount = cart.Sum(x => x.Price * x.Quantity),
                Status = "Pending"
            };

            _context.Orders.Add(order);
            _context.SaveChanges();

            foreach (var item in cart)
            {
                var detail = new OrderDetail
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Price
                };

                _context.OrderDetails.Add(detail);
            }

            _context.SaveChanges();

            HttpContext.Session.Remove("Cart");

            TempData["Success"] = "Đặt hàng thành công";

            return RedirectToAction("Index", "Home");
        }
    }
}