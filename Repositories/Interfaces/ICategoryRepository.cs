using CareLink.Data.Entities;

namespace CareLink.Repositories.Interfaces;

public interface ICategoryRepository : IRepository<Category>
{
    Task<IEnumerable<Category>> GetAllWithDetailsAsync();
    Task<Category?> GetByIdWithDetailsAsync(int id);
    Task<IEnumerable<Category>> GetByCategoryTypeAsync(int categoryTypeId);
}
