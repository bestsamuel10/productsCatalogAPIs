namespace ProductCatalog.Domain
{
    public abstract class BaseEntity
    {
        public Guid Id { get; protected set; } = Guid.NewGuid();
        public string CreatedBy { get; protected set; } = "system";
        public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; protected set; }

        public void SetUpdated(string updatedBy)
        {
            UpdatedAt = DateTime.UtcNow;
            CreatedBy = updatedBy;
        }
    }
}