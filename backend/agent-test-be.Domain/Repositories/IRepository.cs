namespace agent_test_be.Domain.Repositories;

/// <summary>
/// Generic repository interface for CRUD operations
/// </summary>
public interface IRepository<T> where T : class
{
    /// <summary>
    /// Get all entities
    /// </summary>
    Task<IEnumerable<T>> GetAllAsync();

    /// <summary>
    /// Get entity by ID
    /// </summary>
    Task<T?> GetByIdAsync(Guid id);

    /// <summary>
    /// Get first entity matching predicate
    /// </summary>
    Task<T?> GetFirstAsync(Func<T, bool> predicate);

    /// <summary>
    /// Get all entities matching predicate
    /// </summary>
    Task<IEnumerable<T>> GetWhereAsync(Func<T, bool> predicate);

    /// <summary>
    /// Add new entity
    /// </summary>
    Task<T> AddAsync(T entity);

    /// <summary>
    /// Update existing entity
    /// </summary>
    Task<T> UpdateAsync(T entity);

    /// <summary>
    /// Delete entity by ID (soft delete)
    /// </summary>
    Task<bool> DeleteAsync(Guid id);

    /// <summary>
    /// Hard delete entity
    /// </summary>
    Task<bool> HardDeleteAsync(Guid id);

    /// <summary>
    /// Check if entity exists by ID
    /// </summary>
    Task<bool> ExistsAsync(Guid id);

    /// <summary>
    /// Get count of all entities
    /// </summary>
    Task<int> CountAsync();

    /// <summary>
    /// Save changes to database
    /// </summary>
    Task<int> SaveChangesAsync();
}
