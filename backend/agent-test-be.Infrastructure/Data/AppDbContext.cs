using Microsoft.EntityFrameworkCore;
using agent_test_be.Domain.Entities;

namespace agent_test_be.Infrastructure.Data;

/// <summary>
/// Entity Framework Core database context for PostgreSQL
/// </summary>
public class AppDbContext : DbContext
{
    /// <summary>
    /// DbSet for Products
    /// </summary>
    public DbSet<Product> Products { get; set; } = null!;

    /// <summary>
    /// Constructor
    /// </summary>
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Configure model conventions and relationships
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply snake_case naming convention for PostgreSQL
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            // Table names
            var tableName = entity.GetTableName();
            if (tableName != null)
            {
                modelBuilder.Entity(entity.Name).ToTable(ToSnakeCase(tableName));
            }

            // Column names
            foreach (var property in entity.GetProperties())
            {
                var columnName = property.GetColumnName();
                if (columnName != null)
                {
                    property.SetColumnName(ToSnakeCase(columnName));
                }
            }
        }

        // Configure Product entity
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(e => e.Description)
                .HasMaxLength(1000);

            entity.Property(e => e.Price)
                .HasPrecision(18, 2);

            entity.Property(e => e.Stock)
                .HasDefaultValue(0);

            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()");

            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()");

            // Index for soft deletes
            entity.HasQueryFilter(p => !p.IsDeleted);
        });
    }

    /// <summary>
    /// Convert PascalCase to snake_case
    /// </summary>
    private static string ToSnakeCase(string input)
    {
        var builder = new System.Text.StringBuilder();
        for (int i = 0; i < input.Length; i++)
        {
            if (char.IsUpper(input[i]) && i > 0)
            {
                builder.Append('_');
            }
            builder.Append(char.ToLower(input[i]));
        }
        return builder.ToString();
    }
}
