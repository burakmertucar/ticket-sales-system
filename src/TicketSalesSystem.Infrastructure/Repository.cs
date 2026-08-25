using Microsoft.EntityFrameworkCore;
using TicketSalesSystem.Application;

namespace TicketSalesSystem.Infrastructure;

public class Repository<T>(ApplicationDbContext db) : IRepository<T> where T : class
{
    public IQueryable<T> Query() => db.Set<T>();
    public Task<T?> GetAsync(Guid id, CancellationToken ct = default) => db.Set<T>().FindAsync([id], ct).AsTask();
    public Task AddAsync(T entity, CancellationToken ct = default) => db.Set<T>().AddAsync(entity, ct).AsTask();
    public void Remove(T entity) => db.Set<T>().Remove(entity);
}
