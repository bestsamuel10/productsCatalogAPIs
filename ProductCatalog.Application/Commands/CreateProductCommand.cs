namespace ProductCatalog.Application.Commands
{
    public class CreateProductCommand
    {
        public string Name { get; set; } = string.Empty;
        public string SkuCode { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Currency { get; set; } = "USD";
        public Guid CategoryId { get; set; }
    }
}