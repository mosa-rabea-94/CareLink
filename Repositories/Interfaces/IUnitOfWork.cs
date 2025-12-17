namespace CareLink.Repositories.Interfaces;

public interface IUnitOfWork : IDisposable
{
    ICustomerRepository Customers { get; }
    ICategoryRepository Categories { get; }
    ICustomerCategoryLinkRepository CustomerCategoryLinks { get; }
    IGenderRepository Genders { get; }
    ICustomerTypeRepository CustomerTypes { get; }
    ICategoryTypeRepository CategoryTypes { get; }

    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
