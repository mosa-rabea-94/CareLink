using CareLink.Data.Entities;

namespace CareLink.Repositories.Interfaces;

public interface ICustomerRepository : IRepository<Customer>
{
    Task<IEnumerable<Customer>> GetAllWithDetailsAsync();
    Task<Customer?> GetByIdWithDetailsAsync(int id);
    Task<IEnumerable<Customer>> GetByCustomerTypeAsync(int customerTypeId);
    Task<IEnumerable<Customer>> SearchAsync(string searchTerm);
}
