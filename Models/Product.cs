
using System.ComponentModel.DataAnnotations;

namespace TaxInvoiceGenerator.Models
{
    public class Product
    {
        public int Id { get; set; }

     
        public string? UserId { get; set; }

        [Required]
        [StringLength(100)]
        public string ProductName { get; set; } = string.Empty;

        [StringLength(20)]
        public string? HSNCode { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public decimal GSTPercent { get; set; }
    }
}
