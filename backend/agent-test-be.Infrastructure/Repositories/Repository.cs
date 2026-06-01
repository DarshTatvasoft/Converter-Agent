using Microsoft.EntityFrameworkCore;
using agent_test_be.Domain.Entities;
using agent_test_be.Domain.Repositories;
using agent_test_be.Infrastructure.Data;

namespace agent_test_be.Infrastructure.Repositories;

/// <summary>
/// Generic repository implementation
/// </summary>
public class Repository<T> : IRepository<T> where T : BaseEntity
{
    private readonly AppDbContext _context;
    private readonly DbSet<T> _dbSet;

    /// <summary>
    /// Constructor
    /// </summary>
    public Repository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    /// <summary>
    /// Get all non-deleted entities
    /// </summary>
    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet
            .Where(e => !e.IsDeleted)
            .AsNoTracking()
            .ToListAsync();
    }

    /// <summary>
    /// Get entity by ID
    /// </summary>
    public async Task<T?> GetByIdAsync(Guid id)
    {
        return await _dbSet
            .Where(e => e.Id == id && !e.IsDeleted)
            .AsNoTracking()
            .FirstOrDefaultAsync();
    }

    /// <summary>
    /// Get first entity matching predicate
    /// </summary>
    public async Task<T?> GetFirstAsync(Func<T, bool> predicate)
    {
        return await Task.FromResult(
            _dbSet
                .Where(e => !e.IsDeleted)
                .FirstOrDefault(predicate)
        );
    }

    /// <summary>
    /// Get all entities matching predicate
    /// </summary>
    public async Task<IEnumerable<T>> GetWhereAsync(Func<T, bool> predicate)
    {
        return await Task.FromResult(
            _dbSet
                .Where(e => !e.IsDeleted && predicate(e))
                .AsEnumerable()
        );
    }

    /// <summary>
    /// Add new entity
    /// </summary>
    public async Task<T> AddAsync(T entity)
    {
        entity.CreatedAt = DateTime.UtcNow;
        entity.UpdatedAt = DateTime.UtcNow;
        _dbSet.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    /// <summary>
    /// Update existing entity
    /// </summary>
    public async Task<T> UpdateAsync(T entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    /// <summary>
    /// Soft delete entity
    /// </summary>
    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await _dbSet.FindAsync(id);
        if (entity == null)
            return false;

        entity.IsDeleted = true;
        entity.UpdatedAt = DateTime.UtcNow;
        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Hard delete entity (permanent)
    /// </summary>
    public async Task<bool> HardDeleteAsync(Guid id)
    {
        var entity = await _dbSet.FindAsync(id);
        if (entity == null)
            return false;

        _dbSet.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Check if entity exists
    /// </summary>
    public async Task<bool> ExistsAsync(Guid id)
    {
        return await _dbSet
            .Where(e => e.Id == id && !e.IsDeleted)
            .AnyAsync();
    }

    /// <summary>
    /// Get count of all non-deleted entities
    /// </summary>
    public async Task<int> CountAsync()
    {
        return await _dbSet
            .Where(e => !e.IsDeleted)
            .CountAsync();
    }

    /// <summary>
    /// Save changes to database
    /// </summary>
    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
