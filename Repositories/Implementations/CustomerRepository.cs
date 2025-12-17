using CareLink.Data;
using CareLink.Data.Entities;
using CareLink.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CareLink.Repositories.Implementations;

public class CustomerRepository : Repository<Customer>, ICustomerRepository
{
    public CustomerRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Customer>> GetAllWithDetailsAsync()
    {
        return await _dbSet
            .Include(c => c.Gender)
            .Include(c => c.CustomerType)
            .Include(c => c.CustomerCategoryLinks)
                .ThenInclude(ccl => ccl.Category)
                    .ThenInclude(cat => cat.CategoryType)
            .OrderByDescending(c => c.CreationDate)
            .ToListAsync();
    }

    public async Task<Customer?> GetByIdWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(c => c.Gender)
            .Include(c => c.CustomerType)
            .Include(c => c.CustomerCategoryLinks)
                .ThenInclude(ccl => ccl.Category)
                    .ThenInclude(cat => cat.CategoryType)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<Customer>> GetByCustomerTypeAsync(int customerTypeId)
    {
        return await _dbSet
            .Include(c => c.Gender)
            .Include(c => c.CustomerType)
            .Where(c => c.CustomerTypeId == customerTypeId)
            .OrderByDescending(c => c.CreationDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Customer>> SearchAsync(string searchTerm)
    {
        return await _dbSet
            .Include(c => c.Gender)
            .Include(c => c.CustomerType)
            .Where(c => c.FullName.Contains(searchTerm) ||
                       c.Email.Contains(searchTerm) ||
                       c.Phone.Contains(searchTerm))
            .OrderByDescending(c => c.CreationDate)
            .ToListAsync();
    }
}
