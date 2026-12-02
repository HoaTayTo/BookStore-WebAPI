using BookStore.Api.Models;
using BookStore.Api.Data;
using Microsoft.EntityFrameworkCore;
namespace BookStore.Api.Repositories
{
    public class CategoryRepository: ICategoryRepository
    {
        private readonly AppDbContext _context;

        public CategoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _context.Categories.ToListAsync();
        }
        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories.FindAsync(id);
        }
        public async Task<Category> AddAsync(Category category)
        {
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return category;
        }
        public async Task<bool> ExistsAsync(int id)
        {
            // AnyAsync: Hỏi SQL Server xem có dòng nào trùng Id không (trả về true/false rất nhẹ)
            return await _context.Categories.AnyAsync(c => c.Id == id);
        }
    }
}
