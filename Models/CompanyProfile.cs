
using System.ComponentModel.DataAnnotations;

namespace TaxInvoiceGenerator.Models
{
    public class CompanyProfile
    {
        public int Id { get; set; }

        // Link Company Profile with Registered User
        public string? UserId { get; set; }

        // Basic Business Information
        [Required]
        [StringLength(100)]
        public string CompanyName { get; set; } = string.Empty;

        [StringLength(50)]
        public string? BusinessType { get; set; }

        [StringLength(100)]
        public string? ContactPersonName { get; set; }

        // Contact Information
        [Required]
        [StringLength(15)]
        public string Phone { get; set; } = string.Empty;

        [StringLength(15)]
        public string? AlternatePhone { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        public string Address { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string City { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string State { get; set; } = string.Empty;

        [StringLength(10)]
        public string? PINCode { get; set; }

        // Tax & Registration Information
        [StringLength(15)]
        public string? GSTIN { get; set; }

        [StringLength(10)]
        public string? PANNumber { get; set; }

        [StringLength(5)]
        public string? StateCode { get; set; }

        [StringLength(50)]
        public string? RegistrationNumber { get; set; }

        // Invoice Branding
        public string? LogoPath { get; set; }

        public string? StampPath { get; set; }

        public string? SignaturePath { get; set; }

        // Bank Information
        [StringLength(100)]
        public string? BankName { get; set; }

        [StringLength(30)]
        public string? AccountNumber { get; set; }

        [StringLength(15)]
        public string? IFSCCode { get; set; }

        // Invoice Terms
        public string? TermsAndConditions { get; set; }
    }
}
