namespace ProductCatalog.Domain.Entities
{
    public class Order : BaseEntity
    {
        public string CustomerName { get; private set; }
        public List<OrderItem> Items { get; private set; } = new();

        public Order(string customerName)
        {
            if (string.IsNullOrWhiteSpace(customerName))
                throw new ArgumentException("Customer name cannot be empty");
            CustomerName = customerName;
        }

        public void AddItem(OrderItem item)
        {
            if (item == null) throw new ArgumentException("Order item cannot be null");
            Items.Add(item);
        }
    }
}
