using Microsoft.AspNetCore.Mvc;
using TrendHive.Web.Data;
using TrendHive.Web.Models;

namespace TrendHive.Web.Controllers
{
    public class CartController : Controller
    {
        private readonly TrendHiveDbContext _context;

        public CartController(TrendHiveDbContext context)
        {
            _context = context;
        }

        // SHOW CART PAGE
        public IActionResult Index()
        {
            var cartItems = _context.Cart.ToList();
            return View(cartItems);
        }

        // ADD TO CART
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddToCart([FromBody] AddToCartRequest request)
        {
            if (request == null || request.ProductId == 0)
            {
                return Json("Invalid Product");
            }

            var product = _context.Products
                          .FirstOrDefault(p => p.ProductId == request.ProductId);

            if (product == null)
            {
                return Json("Product Not Found");
            }

            var existingCartItem = _context.Cart
                                   .FirstOrDefault(c => c.ProductId == product.ProductId);

            if (existingCartItem != null)
            {
                existingCartItem.Quantity += 1;
            }
            else
            {
                Cart cart = new Cart()
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    Price = product.ProductPrice,
                    Quantity = 1,
                    ImageUrl = product.ImageUrl
                };

                _context.Cart.Add(cart);
            }

            _context.SaveChanges();

            return Json("Success");
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var item = _context.Cart.Find(id);

            _context.Cart.Remove(item);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // INCREASE QTY
        public IActionResult IncreaseQty(int id)
        {
            var item = _context.Cart.Find(id);
            item.Quantity++;
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // DECREASE QTY
        public IActionResult DecreaseQty(int id)
        {
            var item = _context.Cart.Find(id);

            if (item.Quantity > 1)
                item.Quantity--;

            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
