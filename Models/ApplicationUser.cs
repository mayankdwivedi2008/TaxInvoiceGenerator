using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace TaxInvoiceGenerator.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(50)]
        public string FullName { get; set; } = string.Empty;
    }
}