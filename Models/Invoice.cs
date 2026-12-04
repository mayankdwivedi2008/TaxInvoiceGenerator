
using System.ComponentModel.DataAnnotations;

namespace TaxInvoiceGenerator.Models
{
    public class Invoice
    {
        public int Id { get; set; }

        // Invoice kis logged-in user ka hai
        public string? UserId { get; set; }

        [Required]
        [StringLength(30)]
        public string InvoiceNumber { get; set; } = string.Empty;

        [Required]
        public DateTime InvoiceDate { get; set; } = DateTime.Today;

        [Required]
        public int CustomerId { get; set; }

        public Customer? Customer { get; set; }

        public decimal SubTotal { get; set; }

        public decimal DiscountAmount { get; set; }

        public decimal CGSTAmount { get; set; }

        public decimal SGSTAmount { get; set; }

        public decimal IGSTAmount { get; set; }

        public decimal GrandTotal { get; set; }

        [Required]
        public string PaymentStatus { get; set; } = "Unpaid";

        // One invoice can contain multiple products
        public List<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();
    }
}
