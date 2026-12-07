using BogdaoTech.Domain.Modules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

namespace BogdaoTech.Application.Database;

public interface IApplicationDbContext
{
    DbSet<Module> Modules { get; }

    DatabaseFacade Database { get; }
    
    Task<IDbContextTransaction> BeginTransaction(CancellationToken cancellationToken = default);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
