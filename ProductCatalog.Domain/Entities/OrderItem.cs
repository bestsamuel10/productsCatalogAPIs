using ProductCatalog.Domain.ValueObjects;

namespace ProductCatalog.Domain.Entities
{
    public class OrderItem : BaseEntity
    {
        public Guid ProductId { get; private set; }
        public int Quantity { get; private set; }
        public Money UnitPrice { get; private set; }

        public OrderItem(Guid productId, int quantity, Money unitPrice)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero");

            ProductId = productId;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }

        public Money GetTotal() => new Money(UnitPrice.Amount * Quantity, UnitPrice.Currency);
    }
}
