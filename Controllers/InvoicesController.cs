
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TaxInvoiceGenerator.Data;
using TaxInvoiceGenerator.Models;
using TaxInvoiceGenerator.ViewModels;

namespace TaxInvoiceGenerator.Controllers
{
    public class InvoicesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InvoicesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Logged-in user ki ID
        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        }

        // INVOICE HISTORY
        public IActionResult Index(string searchString)
        {
            string userId = GetUserId();

            var invoices = _context.Invoices
                .Where(i => i.UserId == userId)
                .Include(i => i.Customer)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                invoices = invoices.Where(i =>
                    i.InvoiceNumber.Contains(searchString) ||
                    i.Customer!.CustomerName.Contains(searchString));
            }

            ViewBag.SearchString = searchString;

            var invoiceList = invoices
                .OrderByDescending(i => i.InvoiceDate)
                .ToList();

            return View(invoiceList);
        }

        // INVOICE DETAILS
        public IActionResult Details(int id)
        {
            string userId = GetUserId();

            var invoice = _context.Invoices
                .Where(i => i.Id == id && i.UserId == userId)
                .Include(i => i.Customer)
                .Include(i => i.Items)
                .FirstOrDefault();

            if (invoice == null)
            {
                return NotFound();
            }

            var company = _context.CompanyProfiles
                .FirstOrDefault(c => c.UserId == userId);

            ViewBag.Company = company;

            return View(invoice);
        }

        // CREATE INVOICE - GET
        public IActionResult Create()
        {
            LoadDropdowns();
            return View();
        }

        // CREATE INVOICE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(InvoiceCreateViewModel model)
        {
            string userId = GetUserId();

            if (model.Items == null || model.Items.Count == 0)
            {
                ModelState.AddModelError("", "Please add at least one product.");
            }

            if (model.DiscountAmount < 0)
            {
                ModelState.AddModelError("", "Discount cannot be negative.");
            }

            if (!ModelState.IsValid)
            {
                LoadDropdowns();
                return View(model);
            }

            // Customer must belong to logged-in user
            var customer = _context.Customers
                .FirstOrDefault(c =>
                    c.Id == model.CustomerId &&
                    c.UserId == userId);

            if (customer == null)
            {
                ModelState.AddModelError("CustomerId", "Please select a valid customer.");
                LoadDropdowns();
                return View(model);
            }

            var invoice = new Invoice
            {
                InvoiceNumber = "TEMP",
                InvoiceDate = model.InvoiceDate,
                CustomerId = model.CustomerId,
                PaymentStatus = model.PaymentStatus,
                UserId = userId
            };

            decimal subTotal = 0;
            decimal cgst = 0;
            decimal sgst = 0;
            decimal igst = 0;

            // Current user's company profile
            var companyProfile = _context.CompanyProfiles
                .FirstOrDefault(c => c.UserId == userId);

            string sellerState = companyProfile?.State ?? "Delhi";

            // PROCESS INVOICE ITEMS
            foreach (var item in model.Items)
            {
                if (item.Quantity <= 0)
                {
                    ModelState.AddModelError("", "Quantity must be greater than zero.");
                    LoadDropdowns();
                    return View(model);
                }

                // Product must belong to logged-in user
                var product = _context.Products
                    .FirstOrDefault(p =>
                        p.Id == item.ProductId &&
                        p.UserId == userId);

                if (product == null)
                {
                    ModelState.AddModelError("", "A selected product was not found.");
                    LoadDropdowns();
                    return View(model);
                }

                decimal taxableAmount = product.Price * item.Quantity;

                decimal gstAmount =
                    taxableAmount * product.GSTPercent / 100;

                decimal itemCGST = 0;
                decimal itemSGST = 0;
                decimal itemIGST = 0;

                // GST CALCULATION
                if (sellerState.Equals(
                    customer.State,
                    StringComparison.OrdinalIgnoreCase))
                {
                    itemCGST = gstAmount / 2;
                    itemSGST = gstAmount / 2;
                }
                else
                {
                    itemIGST = gstAmount;
                }

                // CREATE INVOICE ITEM
                var invoiceItem = new InvoiceItem
                {
                    ProductId = product.Id,
                    ProductName = product.ProductName,
                    HSNCode = product.HSNCode,
                    Quantity = item.Quantity,
                    Rate = product.Price,
                    GSTPercent = product.GSTPercent,
                    TaxableAmount = taxableAmount,
                    CGSTAmount = Math.Round(itemCGST, 2),
                    SGSTAmount = Math.Round(itemSGST, 2),
                    IGSTAmount = Math.Round(itemIGST, 2),
                    TotalAmount = Math.Round(
                        taxableAmount + gstAmount, 2)
                };

                invoice.Items.Add(invoiceItem);

                subTotal += taxableAmount;
                cgst += itemCGST;
                sgst += itemSGST;
                igst += itemIGST;
            }

            // DISCOUNT VALIDATION
            if (model.DiscountAmount > subTotal)
            {
                ModelState.AddModelError(
                    "DiscountAmount",
                    "Discount cannot exceed subtotal.");

                LoadDropdowns();
                return View(model);
            }

            // SAVE TOTALS
            invoice.SubTotal = Math.Round(subTotal, 2);
            invoice.DiscountAmount = model.DiscountAmount;
            invoice.CGSTAmount = Math.Round(cgst, 2);
            invoice.SGSTAmount = Math.Round(sgst, 2);
            invoice.IGSTAmount = Math.Round(igst, 2);

            invoice.GrandTotal = Math.Round(
                subTotal + cgst + sgst + igst - model.DiscountAmount,
                2);

            // GENERATE INVOICE NUMBER
            invoice.InvoiceNumber =
                "INV-" + DateTime.Now.ToString("yyyyMMddHHmmss");

            // SAVE IN DATABASE
            _context.Invoices.Add(invoice);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // EDIT INVOICE - GET
        public IActionResult Edit(int id)
        {
            string userId = GetUserId();

            var invoice = _context.Invoices
                .Where(i => i.Id == id && i.UserId == userId)
                .Include(i => i.Items)
                .FirstOrDefault();

            if (invoice == null)
            {
                return NotFound();
            }

            var model = new InvoiceEditViewModel
            {
                InvoiceId = invoice.Id,
                CustomerId = invoice.CustomerId,
                InvoiceDate = invoice.InvoiceDate,
                DiscountAmount = invoice.DiscountAmount,
                PaymentStatus = invoice.PaymentStatus,
                Items = invoice.Items.Select(item => new InvoiceItemInputModel
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity
                }).ToList()
            };

            LoadDropdowns();

            return View(model);
        }


        // EDIT INVOICE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(InvoiceEditViewModel model)
        {
            string userId = GetUserId();

            var invoice = _context.Invoices
                .Include(i => i.Items)
                .FirstOrDefault(i => i.Id == model.InvoiceId && i.UserId == userId);

            if (invoice == null)
            {
                return NotFound();
            }

            if (model.Items == null || model.Items.Count == 0)
            {
                ModelState.AddModelError("", "Please add at least one product.");
            }

            if (model.DiscountAmount < 0)
            {
                ModelState.AddModelError("", "Discount cannot be negative.");
            }

            var customer = _context.Customers
                .FirstOrDefault(c => c.Id == model.CustomerId && c.UserId == userId);

            if (customer == null)
            {
                ModelState.AddModelError("CustomerId", "Please select a valid customer.");
            }

            if (!ModelState.IsValid)
            {
                LoadDropdowns();
                return View(model);
            }

            var company = _context.CompanyProfiles
                .FirstOrDefault(c => c.UserId == userId);

            string sellerState = company?.State ?? "Delhi";

            decimal subTotal = 0;
            decimal cgst = 0;
            decimal sgst = 0;
            decimal igst = 0;

            var updatedItems = new List<InvoiceItem>();

            foreach (var item in model.Items)
            {
                if (item.Quantity <= 0)
                {
                    ModelState.AddModelError("", "Quantity must be greater than zero.");
                    LoadDropdowns();
                    return View(model);
                }

                var product = _context.Products
                    .FirstOrDefault(p => p.Id == item.ProductId && p.UserId == userId);

                if (product == null)
                {
                    ModelState.AddModelError("", "Invalid product selected.");
                    LoadDropdowns();
                    return View(model);
                }

                decimal taxableAmount = product.Price * item.Quantity;
                decimal gstAmount = taxableAmount * product.GSTPercent / 100;

                decimal itemCGST = 0;
                decimal itemSGST = 0;
                decimal itemIGST = 0;

                if (sellerState.Equals(customer!.State, StringComparison.OrdinalIgnoreCase))
                {
                    itemCGST = gstAmount / 2;
                    itemSGST = gstAmount / 2;
                }
                else
                {
                    itemIGST = gstAmount;
                }

                updatedItems.Add(new InvoiceItem
                {
                    ProductId = product.Id,
                    ProductName = product.ProductName,
                    HSNCode = product.HSNCode,
                    Quantity = item.Quantity,
                    Rate = product.Price,
                    GSTPercent = product.GSTPercent,
                    TaxableAmount = taxableAmount,
                    CGSTAmount = Math.Round(itemCGST, 2),
                    SGSTAmount = Math.Round(itemSGST, 2),
                    IGSTAmount = Math.Round(itemIGST, 2),
                    TotalAmount = Math.Round(taxableAmount + gstAmount, 2)
                });

                subTotal += taxableAmount;
                cgst += itemCGST;
                sgst += itemSGST;
                igst += itemIGST;
            }

            if (model.DiscountAmount > subTotal)
            {
                ModelState.AddModelError("DiscountAmount", "Discount cannot exceed subtotal.");
                LoadDropdowns();
                return View(model);
            }

            // Update invoice information
            invoice.CustomerId = model.CustomerId;
            invoice.InvoiceDate = model.InvoiceDate;
            invoice.PaymentStatus = model.PaymentStatus;
            invoice.SubTotal = Math.Round(subTotal, 2);
            invoice.DiscountAmount = model.DiscountAmount;
            invoice.CGSTAmount = Math.Round(cgst, 2);
            invoice.SGSTAmount = Math.Round(sgst, 2);
            invoice.IGSTAmount = Math.Round(igst, 2);

            invoice.GrandTotal = Math.Round(
                subTotal + cgst + sgst + igst - model.DiscountAmount, 2);

            // Replace old invoice items
            _context.InvoiceItems.RemoveRange(invoice.Items);
            invoice.Items = updatedItems;

            _context.SaveChanges();

            TempData["Success"] = "Invoice updated successfully!";

            return RedirectToAction("Details", new { id = invoice.Id });
        }


        // LOAD ONLY CURRENT USER'S CUSTOMERS AND PRODUCTS
        private void LoadDropdowns()
        {
            string userId = GetUserId();

            ViewBag.Customers = _context.Customers
                .Where(c => c.UserId == userId)
                .ToList();

            ViewBag.Products = _context.Products
                .Where(p => p.UserId == userId)
                .ToList();
        }
    }
}
