using Microsoft.EntityFrameworkCore;
using ProductCatalog.Application.Interfaces;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Infrastructure.Persistence;

namespace ProductCatalog.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ProductCatalogDbContext _context;

        public OrderRepository(ProductCatalogDbContext context)
        {
            _context = context;
        }

        public async Task<Order?> GetByIdAsync(Guid id) =>
            await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id);

        public async Task<List<Order>> GetAllAsync() =>
            await _context.Orders
                .Include(o => o.Items)
                .ToListAsync();

        public async Task AddAsync(Order order) =>
            await _context.Orders.AddAsync(order);

        public void Update(Order order) =>
            _context.Orders.Update(order);

        public void Delete(Order order) =>
            _context.Orders.Remove(order);




      public async Task<List<Product>> GetPagedAsync(int pageNumber, int pageSize) =>
    await _context.Products
        .AsNoTracking()
        .OrderBy(p => p.Name) // ✅ consistent ordering
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync();

    }
}
