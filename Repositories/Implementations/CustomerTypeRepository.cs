using CareLink.Data;
using CareLink.Data.Entities;
using CareLink.Repositories.Interfaces;

namespace CareLink.Repositories.Implementations;

public class CustomerTypeRepository : Repository<CustomerType>, ICustomerTypeRepository
{
    public CustomerTypeRepository(ApplicationDbContext context) : base(context)
    {
    }
}
