using ProductCatalog.Application.Interfaces;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.ValueObjects;

namespace ProductCatalog.Application.Services
{
    public class ProductService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> CreateProductAsync(string name, string skuCode, decimal price, string currency, Guid categoryId)
        {
            var sku = new SKU(skuCode);
            var money = new Money(price, currency);
            var product = new Product(name, sku, money, categoryId);

            await _unitOfWork.Products.AddAsync(product);
            await _unitOfWork.SaveChangesAsync();

            return product.Id;
        }

        public async Task<Product?> GetProductByIdAsync(Guid id) =>
            await _unitOfWork.Products.GetByIdAsync(id);

        public async Task<List<Product>> GetAllProductsAsync() =>
            await _unitOfWork.Products.GetAllAsync();
    }
}
