using Golabgiri.Application.Repositories;
using Golabgiri.Infrastracture.Context;
using Microsoft.EntityFrameworkCore;

namespace Golabgiri.Infrastracture.Persistence.SqlServer.Ef_Core.Repositories;

public class GenericRepository<TEntity>(ApplicationDbContext context) : IGenericRepository<TEntity>
where TEntity : class
{
protected readonly ApplicationDbContext Context = context;
protected readonly DbSet<TEntity> DbSet = context.Set<TEntity>();

public virtual async Task<TEntity?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    => await DbSet.FindAsync([id],cancellationToken);

public virtual async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    => await DbSet.AsNoTracking().ToListAsync(cancellationToken);

public virtual async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    => await DbSet.AddAsync(entity, cancellationToken);

public virtual void Update(TEntity entity)
    => DbSet.Update(entity);

public virtual void Remove(TEntity entity)
    => DbSet.Remove(entity);

public virtual Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    => Context.SaveChangesAsync(cancellationToken);
}