using ProductCatalog.Application.Interfaces;

namespace ProductCatalog.Tests.Mocks
{
    public class FakeUnitOfWork : IUnitOfWork
    {
        public IProductRepository Products { get; } = new FakeProductRepository();
        public IOrderRepository Orders { get; } = new FakeOrderRepository();
        public ICategoryRepository Categories { get; } = new FakeCategoryRepository();

        public Task<int> SaveChangesAsync() => Task.FromResult(1);
    }
}
