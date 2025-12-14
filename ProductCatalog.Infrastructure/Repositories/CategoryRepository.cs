using Microsoft.EntityFrameworkCore;
using ProductCatalog.Application.Interfaces;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Infrastructure.Persistence;

namespace ProductCatalog.Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ProductCatalogDbContext _context;

        public CategoryRepository(ProductCatalogDbContext context)
        {
            _context = context;
        }

        public async Task<Category?> GetByIdAsync(Guid id) =>
            await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id);

        public async Task<List<Category>> GetAllAsync() =>
            await _context.Categories
                .Include(c => c.Products)
                .ToListAsync();

        public async Task AddAsync(Category category) =>
            await _context.Categories.AddAsync(category);

        public void Update(Category category) =>
            _context.Categories.Update(category);

        public void Delete(Category category) =>
            _context.Categories.Remove(category);



        public async Task<List<Product>> GetPagedAsync(int pageNumber, int pageSize) =>
    await _context.Products
        .AsNoTracking()
        .OrderBy(p => p.Name) // ✅ consistent ordering
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    }
}
