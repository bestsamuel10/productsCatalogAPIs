namespace ProductCatalog.Api.DTOs
{
    public class ProductCreateDto
    {
        public string Name { get; set; }
        public string SkuCode { get; set; }
        public decimal Price { get; set; }
        public string Currency { get; set; }
        public Guid CategoryId { get; set; }
    }
}
