using Microsoft.EntityFrameworkCore.Storage;

namespace StatImageGen.Api.Core;

public interface IUnitOfWork
{
    IRepository<T> GetRepository<T>() where T : class;
    Task<int> SaveAsync();
    int Save();
    Task<IDbContextTransaction> BeginTransactionAsync(bool useIfExists = false);
}