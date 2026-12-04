
using System.ComponentModel.DataAnnotations;

namespace TaxInvoiceGenerator.Models
{
    public class Customer
    {
        public int Id { get; set; }

        
        public string? UserId { get; set; }

        [Required]
        [StringLength(100)]
        public string CustomerName { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Email { get; set; }

        [Required]
        [StringLength(15)]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public string Address { get; set; } = string.Empty;

        [StringLength(15)]
        public string? GSTIN { get; set; }

        [Required]
        [StringLength(50)]
        public string State { get; set; } = string.Empty;
    }
}
