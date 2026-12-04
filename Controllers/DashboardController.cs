
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TaxInvoiceGenerator.Data;

namespace TaxInvoiceGenerator.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Logged-in user ki ID
        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        }

        public IActionResult Index()
        {
            string userId = GetUserId();

            // Sirf current user ki invoices
            var invoices = _context.Invoices
                .Where(i => i.UserId == userId)
                .ToList();

            ViewBag.TotalInvoices = invoices.Count;

            ViewBag.TotalSales = invoices.Sum(i => i.GrandTotal);

            ViewBag.PaidAmount = invoices
                .Where(i => i.PaymentStatus == "Paid")
                .Sum(i => i.GrandTotal);

            ViewBag.PendingAmount = invoices
                .Where(i => i.PaymentStatus != "Paid")
                .Sum(i => i.GrandTotal);

            // Sirf current user ki recent invoices
            var recentInvoices = _context.Invoices
                .Where(i => i.UserId == userId)
                .Include(i => i.Customer)
                .OrderByDescending(i => i.InvoiceDate)
                .Take(5)
                .ToList();

            return View(recentInvoices);
        }
    }
}
