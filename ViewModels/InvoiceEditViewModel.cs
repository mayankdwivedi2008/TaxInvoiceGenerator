
using System.ComponentModel.DataAnnotations;

namespace TaxInvoiceGenerator.ViewModels
{
    public class InvoiceEditViewModel : InvoiceCreateViewModel
    {
        [Required]
        public int InvoiceId { get; set; }
    }
}
