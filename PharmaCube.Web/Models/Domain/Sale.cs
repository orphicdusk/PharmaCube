namespace PharmaCube.Web.Models.Domain
{
    public class Sale
    {
        public int Id { get; set; }
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string? CustomerName { get; set; }
        public decimal TotalAmount { get; set; }

        public List<SaleItem> Items { get; set; } = new();
    }
}
