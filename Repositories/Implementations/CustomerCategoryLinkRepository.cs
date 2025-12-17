using CareLink.Data;
using CareLink.Data.Entities;
using CareLink.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CareLink.Repositories.Implementations;

public class CustomerCategoryLinkRepository : Repository<CustomerCategoryLink>, ICustomerCategoryLinkRepository
{
    public CustomerCategoryLinkRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<CustomerCategoryLink>> GetByCustomerIdAsync(int customerId)
    {
        return await _dbSet
            .Include(ccl => ccl.Category)
                .ThenInclude(c => c.CategoryType)
            .Include(ccl => ccl.Customer)
            .Where(ccl => ccl.CustomerId == customerId)
            .OrderByDescending(ccl => ccl.CreationDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<CustomerCategoryLink>> GetByCategoryIdAsync(int categoryId)
    {
        return await _dbSet
            .Include(ccl => ccl.Customer)
                .ThenInclude(c => c.CustomerType)
            .Include(ccl => ccl.Customer)
                .ThenInclude(c => c.Gender)
            .Include(ccl => ccl.Category)
            .Where(ccl => ccl.CategoryId == categoryId)
            .OrderByDescending(ccl => ccl.CreationDate)
            .ToListAsync();
    }

    public async Task<CustomerCategoryLink?> GetLinkAsync(int customerId, int categoryId)
    {
        return await _dbSet
            .Include(ccl => ccl.Customer)
            .Include(ccl => ccl.Category)
            .FirstOrDefaultAsync(ccl => ccl.CustomerId == customerId && ccl.CategoryId == categoryId);
    }

    public async Task<bool> LinkExistsAsync(int customerId, int categoryId)
    {
        return await _dbSet.AnyAsync(ccl => ccl.CustomerId == customerId && ccl.CategoryId == categoryId);
    }
}
