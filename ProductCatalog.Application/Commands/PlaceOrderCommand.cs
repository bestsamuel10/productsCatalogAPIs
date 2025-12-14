namespace ProductCatalog.Application.Commands
{
    public class PlaceOrderCommand
    {
        public string CustomerName { get; set; } = string.Empty;
        public List<OrderItemDto> Items { get; set; } = new();

        public class OrderItemDto
        {
            public Guid ProductId { get; set; }
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            public string Currency { get; set; } = "USD";
        }
    }
}