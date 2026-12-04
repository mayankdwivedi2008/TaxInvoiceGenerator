
using System.ComponentModel.DataAnnotations;

namespace TaxInvoiceGenerator.ViewModels
{
    public class InvoiceCreateViewModel
    {
        [Required]
        public int CustomerId { get; set; }

        [Required]
        public DateTime InvoiceDate { get; set; } = DateTime.Today;

        public decimal DiscountAmount { get; set; }

        public string PaymentStatus { get; set; } = "Unpaid";

        public List<InvoiceItemInputModel> Items { get; set; } = new();
    }

    public class InvoiceItemInputModel
    {
        [Required]
        public int ProductId { get; set; }

        [Range(1, 10000)]
        public int Quantity { get; set; } = 1;
    }
}
