using CareLink.Data;
using CareLink.Data.Entities;
using CareLink.Repositories.Interfaces;

namespace CareLink.Repositories.Implementations;

public class GenderRepository : Repository<Gender>, IGenderRepository
{
    public GenderRepository(ApplicationDbContext context) : base(context)
    {
    }
}
