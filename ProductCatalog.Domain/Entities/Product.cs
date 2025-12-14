using ProductCatalog.Domain.ValueObjects;
using ProductCatalog.Domain.Enums;

namespace ProductCatalog.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; private set; }
        public SKU Sku { get; private set; }
        public Money Price { get; private set; }
        public ProductStatus Status { get; private set; }
        public Guid CategoryId { get; private set; }
        public Category Category { get; private set; }
        public List<Picture> Pictures { get; private set; } = new();

        public Product(string name, SKU sku, Money price, Guid categoryId)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name cannot be empty");

            Name = name;
            Sku = sku;
            Price = price;
            Status = ProductStatus.Active;
            CategoryId = categoryId;
        }

        public void ChangePrice(Money newPrice)
        {
            if (newPrice.Amount <= 0)
                throw new ArgumentException("Price must be greater than zero");
            Price = newPrice;
        }
    }
}
