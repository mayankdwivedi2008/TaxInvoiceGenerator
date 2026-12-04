
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using TaxInvoiceGenerator.Data;
using TaxInvoiceGenerator.Models;

namespace TaxInvoiceGenerator.Controllers
{
    public class CompanyController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public CompanyController(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        }

        // Company Profile Page
        public IActionResult Index()
        {
            string userId = GetUserId();

            var company = _context.CompanyProfiles
                .FirstOrDefault(c => c.UserId == userId);

            if (company == null)
            {
                company = new CompanyProfile
                {
                    UserId = userId
                };
            }

            return View(company);
        }

        // Save Company Details
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(
            CompanyProfile model,
            IFormFile? LogoFile,
            IFormFile? StampFile,
            IFormFile? SignatureFile)
        {
            string userId = GetUserId();

            if (!IsValidImage(LogoFile))
                ModelState.AddModelError("LogoFile",
                    "Logo must be JPG, PNG or WEBP and maximum 2 MB.");

            if (!IsValidImage(StampFile))
                ModelState.AddModelError("StampFile",
                    "Stamp must be JPG, PNG or WEBP and maximum 2 MB.");

            if (!IsValidImage(SignatureFile))
                ModelState.AddModelError("SignatureFile",
                    "Signature must be JPG, PNG or WEBP and maximum 2 MB.");

            if (!ModelState.IsValid)
                return View(model);

            var company = _context.CompanyProfiles
                .FirstOrDefault(c => c.UserId == userId);

            if (company == null)
            {
                company = new CompanyProfile
                {
                    UserId = userId
                };

                _context.CompanyProfiles.Add(company);
            }

            company.CompanyName = model.CompanyName;
            company.BusinessType = model.BusinessType;
            company.ContactPersonName = model.ContactPersonName;

            company.Phone = model.Phone;
            company.AlternatePhone = model.AlternatePhone;
            company.Email = model.Email;

            company.Address = model.Address;
            company.City = model.City;
            company.State = model.State;
            company.PINCode = model.PINCode;

            company.GSTIN = model.GSTIN;
            company.PANNumber = model.PANNumber;
            company.StateCode = model.StateCode;
            company.RegistrationNumber = model.RegistrationNumber;

            company.BankName = model.BankName;
            company.AccountNumber = model.AccountNumber;
            company.IFSCCode = model.IFSCCode;

            company.TermsAndConditions = model.TermsAndConditions;

            if (LogoFile != null)
                company.LogoPath = await SaveImage(LogoFile, userId);

            if (StampFile != null)
                company.StampPath = await SaveImage(StampFile, userId);

            if (SignatureFile != null)
                company.SignaturePath = await SaveImage(SignatureFile, userId);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Company profile updated successfully!";

            return RedirectToAction("Index");
        }

        // Validate Image
        private bool IsValidImage(IFormFile? file)
        {
            if (file == null)
                return true;

            string[] allowedExtensions =
                { ".jpg", ".jpeg", ".png", ".webp" };

            string extension =
                Path.GetExtension(file.FileName).ToLowerInvariant();

            return allowedExtensions.Contains(extension)
                   && file.Length > 0
                   && file.Length <= 2 * 1024 * 1024;
        }

        // Save Image in User-Specific Folder
        private async Task<string> SaveImage(
            IFormFile file,
            string userId)
        {
            string folderPath = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "company",
                userId
            );

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            string extension =
                Path.GetExtension(file.FileName).ToLowerInvariant();

            string fileName = Guid.NewGuid().ToString() + extension;

            string filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/uploads/company/{userId}/{fileName}";
        }
    }
}
