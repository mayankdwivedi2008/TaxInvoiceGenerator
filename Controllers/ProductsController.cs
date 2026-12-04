
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaxInvoiceGenerator.Data;
using TaxInvoiceGenerator.Models;

namespace TaxInvoiceGenerator.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Logged-in user ki ID
        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        }

        // Sirf apne products
        public IActionResult Index()
        {
            string userId = GetUserId();

            var products = _context.Products
                .Where(p => p.UserId == userId)
                .ToList();

            return View(products);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product product)
        {
            if (ModelState.IsValid)
            {
                product.UserId = GetUserId();

                _context.Products.Add(product);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(product);
        }

        // Sirf apna product edit
        public IActionResult Edit(int id)
        {
            string userId = GetUserId();

            var product = _context.Products
                .FirstOrDefault(p => p.Id == id && p.UserId == userId);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Product product)
        {
            if (id != product.Id)
            {
                return NotFound();
            }

            string userId = GetUserId();

            var existingProduct = _context.Products
                .FirstOrDefault(p => p.Id == id && p.UserId == userId);

            if (existingProduct == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                existingProduct.ProductName = product.ProductName;
                existingProduct.HSNCode = product.HSNCode;
                existingProduct.Price = product.Price;
                existingProduct.GSTPercent = product.GSTPercent;

                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(product);
        }

        // Sirf apna product delete
        public IActionResult Delete(int id)
        {
            string userId = GetUserId();

            var product = _context.Products
                .FirstOrDefault(p => p.Id == id && p.UserId == userId);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            string userId = GetUserId();

            var product = _context.Products
                .FirstOrDefault(p => p.Id == id && p.UserId == userId);

            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
