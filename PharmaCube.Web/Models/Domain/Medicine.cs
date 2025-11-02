using System.ComponentModel.DataAnnotations;

namespace PharmaCube.Web.Models.Domain
{
    public class Medicine
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, Display(Name = "Batch No.")]
        public string BatchNumber { get; set; } = string.Empty;

        [Required, Display(Name = "Supplier")]
        public int SupplierId { get; set; }
        public Supplier? Supplier { get; set; }

        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }

        [DataType(DataType.Date), Display(Name = "Expiry Date")]
        public DateTime ExpiryDate { get; set; }

        [Range(0, 1000000), DataType(DataType.Currency), Display(Name = "Unit Price")]
        public decimal UnitPrice { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAtUtc { get; set; }
    }
}
