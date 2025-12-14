using Microsoft.EntityFrameworkCore;
using ProductCatalog.Application.Interfaces;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Infrastructure.Persistence;

namespace ProductCatalog.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ProductCatalogDbContext _context;

        public ProductRepository(ProductCatalogDbContext context)
        {
            _context = context;
        }

        public async Task<Product?> GetByIdAsync(Guid id) =>
            await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Pictures)
                .FirstOrDefaultAsync(p => p.Id == id);

        public async Task<List<Product>> GetAllAsync() =>
            await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Pictures)
                .ToListAsync();

        public async Task AddAsync(Product product) =>
            await _context.Products.AddAsync(product);

        public void Update(Product product) =>
            _context.Products.Update(product);

        public void Delete(Product product) =>
            _context.Products.Remove(product);

        public async Task<List<Product>> GetPagedAsync(int pageNumber, int pageSize) =>
        await _context.Products
            .AsNoTracking()
            .OrderBy(p => p.Name) // ✅ consistent ordering
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();






    }
}
