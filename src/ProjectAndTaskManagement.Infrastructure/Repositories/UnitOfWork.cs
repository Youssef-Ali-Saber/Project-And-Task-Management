using ProjectAndTaskManagement.Domain.Interfaces;
using ProjectAndTaskManagement.Infrastructure.Data;

namespace ProjectAndTaskManagement.Infrastructure.Repositories;

public class UnitOfWork(ApplicationDbContext dbContext) : IUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.SaveChangesAsync(cancellationToken);
    }
}
