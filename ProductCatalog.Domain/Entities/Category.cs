namespace ProductCatalog.Domain.Entities
{
    public class Category : BaseEntity
    {
        public string Name { get; private set; }
        public List<Product> Products { get; private set; } = new();

        public Category(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Category name cannot be empty");
            Name = name;
        }
    }
}