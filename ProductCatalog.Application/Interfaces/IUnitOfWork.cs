namespace ProductCatalog.Application.Interfaces
{
    public interface IUnitOfWork
    {
        IProductRepository Products { get; }
        IOrderRepository Orders { get; }
        ICategoryRepository Categories { get; }
        Task<int> SaveChangesAsync();
    }
}