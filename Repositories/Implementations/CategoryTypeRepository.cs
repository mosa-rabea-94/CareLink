using CareLink.Data;
using CareLink.Data.Entities;
using CareLink.Repositories.Interfaces;

namespace CareLink.Repositories.Implementations;

public class CategoryTypeRepository : Repository<CategoryType>, ICategoryTypeRepository
{
    public CategoryTypeRepository(ApplicationDbContext context) : base(context)
    {
    }
}
