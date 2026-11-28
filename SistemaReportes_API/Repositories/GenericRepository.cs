using Microsoft.EntityFrameworkCore;
using SistemaReportes_API.Data;

namespace SistemaReportes_API.Repositories
{
    public class GenericRepository<T> where T : class
    {
        protected readonly SistemareportesmantenimientoContext context;
        protected readonly DbSet<T> dbSet;

        public GenericRepository(SistemareportesmantenimientoContext context)
        {
            this.context = context;
            this.dbSet = context.Set<T>();
        }
        public Task<List<T>> GetAllAsync()
        {
            return dbSet.ToListAsync();
        }
        public virtual async Task<T?> GetByIdAsync(int id)
        {
            return await dbSet.FindAsync(id);
        }

        public virtual async Task<T> AddAsync(T entity)
        {
            await dbSet.AddAsync(entity);
            await context.SaveChangesAsync();
            return entity;
        }

        public virtual async Task UpdateAsync(T entity)
        {
            dbSet.Update(entity);
            await context.SaveChangesAsync();
        }

        public virtual async Task DeleteAsync(T entity)
        {
            dbSet.Remove(entity);
            await context.SaveChangesAsync();
        }
    }
}

