
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaxInvoiceGenerator.Data;
using TaxInvoiceGenerator.Models;

namespace TaxInvoiceGenerator.Controllers
{
    public class CustomersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CustomersController(ApplicationDbContext applicationDbContext)
        {
            _context = applicationDbContext;
        }

        // Logged-in user ki ID
        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        }

        // Sirf apne customers ki list
        public IActionResult Index()
        {
            string userId = GetUserId();

            var customers = _context.Customers
                .Where(c => c.UserId == userId)
                .ToList();

            return View(customers);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Customer customer)
        {
            if (ModelState.IsValid)
            {
                customer.UserId = GetUserId();

                _context.Customers.Add(customer);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(customer);
        }

        // Sirf apna customer edit kar sakte hain
        public IActionResult Edit(int id)
        {
            string userId = GetUserId();

            var customer = _context.Customers
                .FirstOrDefault(c => c.Id == id && c.UserId == userId);

            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Customer customer)
        {
            if (id != customer.Id)
            {
                return NotFound();
            }

            string userId = GetUserId();

            var existingCustomer = _context.Customers
                .FirstOrDefault(c => c.Id == id && c.UserId == userId);

            if (existingCustomer == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                existingCustomer.CustomerName = customer.CustomerName;
                existingCustomer.Email = customer.Email;
                existingCustomer.Phone = customer.Phone;
                existingCustomer.Address = customer.Address;
                existingCustomer.GSTIN = customer.GSTIN;
                existingCustomer.State = customer.State;

                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(customer);
        }

        // Sirf apna customer delete kar sakte hain
        public IActionResult Delete(int id)
        {
            string userId = GetUserId();

            var customer = _context.Customers
                .FirstOrDefault(c => c.Id == id && c.UserId == userId);

            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            string userId = GetUserId();

            var customer = _context.Customers
                .FirstOrDefault(c => c.Id == id && c.UserId == userId);

            if (customer == null)
            {
                return NotFound();
            }

            _context.Customers.Remove(customer);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
