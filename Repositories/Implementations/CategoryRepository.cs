using CareLink.Data;
using CareLink.Data.Entities;
using CareLink.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CareLink.Repositories.Implementations;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Category>> GetAllWithDetailsAsync()
    {
        return await _dbSet
            .Include(c => c.CategoryType)
            .Include(c => c.CustomerCategoryLinks)
                .ThenInclude(ccl => ccl.Customer)
            .OrderBy(c => c.CategoryType.Name)
            .ThenBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<Category?> GetByIdWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(c => c.CategoryType)
            .Include(c => c.CustomerCategoryLinks)
                .ThenInclude(ccl => ccl.Customer)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<Category>> GetByCategoryTypeAsync(int categoryTypeId)
    {
        return await _dbSet
            .Include(c => c.CategoryType)
            .Where(c => c.CategoryTypeId == categoryTypeId)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }
}
