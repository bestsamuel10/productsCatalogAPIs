using ProductCatalog.Application.Interfaces;
using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Tests.Mocks
{
    public class FakeOrderRepository : IOrderRepository
    {
        private readonly List<Order> _orders = new();

        public Task<Order?> GetByIdAsync(Guid id) =>
            Task.FromResult(_orders.FirstOrDefault(o => o.Id == id));

        public Task<List<Order>> GetAllAsync() =>
            Task.FromResult(_orders.ToList());

        public Task AddAsync(Order order)
        {
            _orders.Add(order);
            return Task.CompletedTask;
        }

        public void Update(Order order) { /* no-op for fake */ }

        public void Delete(Order order) => _orders.Remove(order);
    }
}
