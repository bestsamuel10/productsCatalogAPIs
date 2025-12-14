using ProductCatalog.Application.Interfaces;
using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Application.Services
{
    public class CategoryService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> CreateCategoryAsync(string name)
        {
            var category = new Category(name);
            await _unitOfWork.Categories.AddAsync(category);
            await _unitOfWork.SaveChangesAsync();
            return category.Id;
        }

        public async Task<Category?> GetCategoryByIdAsync(Guid id) =>
            await _unitOfWork.Categories.GetByIdAsync(id);

        public async Task<List<Category>> GetAllCategoriesAsync() =>
            await _unitOfWork.Categories.GetAllAsync();
    }
}