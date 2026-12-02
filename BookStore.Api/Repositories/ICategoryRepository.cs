using BookStore.Api.Models;

namespace BookStore.Api.Repositories
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(int id);
        Task<Category> AddAsync(Category category);
        Task<bool> ExistsAsync(int id); // Kiểm tra nhanh xem CategoryId có tồn tại không
    }
}
