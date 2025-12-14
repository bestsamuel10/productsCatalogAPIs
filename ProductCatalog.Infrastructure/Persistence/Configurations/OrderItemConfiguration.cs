using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Infrastructure.Persistence.Configurations
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.HasKey(i => i.Id);

            builder.Property(i => i.Quantity)
                .IsRequired();

            builder.OwnsOne(i => i.UnitPrice, money =>
            {
                money.Property(m => m.Amount)
                     .HasColumnType("decimal(18,2)");
                money.Property(m => m.Currency)
                     .HasMaxLength(10);
            });
        }
    }
}
