using System.Linq.Expressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProjectAndTaskManagement.Application.Interfaces;
using ProjectAndTaskManagement.Domain.Entities.Base;
using ProjectAndTaskManagement.Domain.Entities.Projects;

namespace ProjectAndTaskManagement.Infrastructure.Data;

public class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options,
    ICurrentUserService currentUserService) 
    : IdentityDbContext<IdentityUser<Guid>, IdentityRole<Guid>, Guid>(options)
{
    
    #region Project entities
    
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectTask> ProjectTasks => Set<ProjectTask>();
    
    #endregion

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Dynamically apply all configurations in this assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // Dynamically apply global soft-delete query filters using reflections
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var isDeletedProperty = entityType.ClrType.GetProperty("IsDeleted");
            if (isDeletedProperty != null && isDeletedProperty.PropertyType == typeof(bool))
            {
                // Parameter: x
                var parameter = Expression.Parameter(entityType.ClrType, "x");
                // Property access: x.IsDeleted
                var property = Expression.Property(parameter, isDeletedProperty);
                // Unary expression: !x.IsDeleted
                var notExpression = Expression.Not(property);
                // Lambda: x => !x.IsDeleted
                var lambda = Expression.Lambda(notExpression, parameter);

                modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
            }
        }
    }
    
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<FullAuditedEntity<Guid>>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreationTime = DateTime.UtcNow;
                    entry.Entity.CreatorId = currentUserService.UserId;
                    entry.Entity.IsDeleted = false;
                    break;
                    
                case EntityState.Modified:
                    entry.Entity.LastModificationTime = DateTime.UtcNow;
                    entry.Entity.LastModifierId = currentUserService.UserId;
                    break;
                    
                case EntityState.Deleted:
                    entry.State = EntityState.Modified;
                    entry.Entity.IsDeleted = true;
                    entry.Entity.DeletionTime = DateTime.UtcNow;
                    entry.Entity.DeleterId = currentUserService.UserId;
                    break;
            }
        }
        
        return await base.SaveChangesAsync(cancellationToken);
    }
}