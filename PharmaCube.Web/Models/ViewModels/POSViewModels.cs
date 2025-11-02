using System.ComponentModel.DataAnnotations;

namespace PharmaCube.Web.Models.ViewModels
{
    public class POSViewModel
    {
        public string? CustomerName { get; set; }
        public List<CartItem> CartItems { get; set; } = new();
        public decimal TotalAmount => CartItems.Sum(item => item.LineTotal);
    }

    public class CartItem
    {
        public int MedicineId { get; set; }
        public string MedicineName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal => Quantity * UnitPrice;
        public int AvailableStock { get; set; }
    }

    public class MedicineSearchResult
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string BatchNumber { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string Label => $"{Name} (Batch: {BatchNumber}) - Stock: {Quantity} - Price: {UnitPrice:C}";
    }

    public class FinalizeSaleRequest
    {
        public string? CustomerName { get; set; }
        
        [Required]
        public List<CartItem> Items { get; set; } = new();
    }
}
