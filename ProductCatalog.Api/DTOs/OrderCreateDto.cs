namespace ProductCatalog.Api.DTOs
{
    public class OrderCreateDto
    {
        public Guid CustomerId { get; set; }
        public List<Guid> ProductIds { get; set; }
    }
}
