using ProductCatalog.Application.Interfaces;
using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Tests.Mocks
{
    public class FakeCategoryRepository : ICategoryRepository
    {
        private readonly List<Category> _categories = new();

        public Task<Category?> GetByIdAsync(Guid id) =>
            Task.FromResult(_categories.FirstOrDefault(c => c.Id == id));

        public Task<List<Category>> GetAllAsync() =>
            Task.FromResult(_categories.ToList());

        public Task AddAsync(Category category)
        {
            _categories.Add(category);
            return Task.CompletedTask;
        }

        public void Update(Category category) { /* no-op for fake */ }

        public void Delete(Category category) => _categories.Remove(category);
    }
}
