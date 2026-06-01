namespace agent_test_be.Domain.Entities;

/// <summary>
/// Base entity class for all domain entities with audit properties
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// Primary key identifier
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Soft delete flag
    /// </summary>
    public bool IsDeleted { get; set; } = false;

    /// <summary>
    /// User or system identifier who created the record
    /// </summary>
    public string CreatedBy { get; set; } = "System";

    /// <summary>
    /// Timestamp when the record was created
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// User or system identifier who last updated the record
    /// </summary>
    public string UpdatedBy { get; set; } = "System";

    /// <summary>
    /// Timestamp when the record was last updated
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
