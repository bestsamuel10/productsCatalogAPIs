using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Infrastructure.Persistence.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(200);

            // Index on Name
            builder.HasIndex(p => p.Name);

            builder.OwnsOne(p => p.Sku, sku =>
            {
                sku.Property(s => s.Code)
                   .IsRequired()
                   .HasMaxLength(50);

                // Unique index on SKU Code
                sku.HasIndex(s => s.Code).IsUnique();
            });

            builder.OwnsOne(p => p.Price, money =>
            {
                money.Property(m => m.Amount)
                     .HasColumnType("decimal(18,2)");
                money.Property(m => m.Currency)
                     .HasMaxLength(10);
            });

            builder.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId);

            builder.HasMany(p => p.Pictures)
                .WithOne()
                .HasForeignKey(pic => pic.ProductId);
        }
    }
}