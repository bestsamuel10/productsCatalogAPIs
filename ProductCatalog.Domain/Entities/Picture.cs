namespace ProductCatalog.Domain.Entities
{
    public class Picture : BaseEntity
    {
        public string Url { get; private set; }
        public Guid ProductId { get; private set; }

        public Picture(string url, Guid productId)
        {
            if (string.IsNullOrWhiteSpace(url))
                throw new ArgumentException("Picture URL cannot be empty");

            Url = url;
            ProductId = productId;
        }
    }
}
