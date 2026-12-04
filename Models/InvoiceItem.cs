using System.ComponentModel.DataAnnotations;

namespace TaxInvoiceGenerator.Models
{
    public class InvoiceItem
    {
        public int Id { get; set; }

        [Required]
        public int InvoiceId { get; set; }

        public Invoice? Invoice { get; set; }

        [Required]
        public int ProductId { get; set; }

        public Product? Product { get; set; }

        [Required]
        public string ProductName { get; set; } = string.Empty;

        public string? HSNCode { get; set; }

        [Required]
        public int Quantity { get; set; }

        public decimal Rate { get; set; }

        public decimal GSTPercent { get; set; }

        public decimal TaxableAmount { get; set; }

        public decimal CGSTAmount { get; set; }

        public decimal SGSTAmount { get; set; }

        public decimal IGSTAmount { get; set; }

        public decimal TotalAmount { get; set; }
    }
}