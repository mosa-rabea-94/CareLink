using CareLink.Data.Entities;

namespace CareLink.Repositories.Interfaces;

public interface ICustomerCategoryLinkRepository : IRepository<CustomerCategoryLink>
{
    Task<IEnumerable<CustomerCategoryLink>> GetByCustomerIdAsync(int customerId);
    Task<IEnumerable<CustomerCategoryLink>> GetByCategoryIdAsync(int categoryId);
    Task<CustomerCategoryLink?> GetLinkAsync(int customerId, int categoryId);
    Task<bool> LinkExistsAsync(int customerId, int categoryId);
}
