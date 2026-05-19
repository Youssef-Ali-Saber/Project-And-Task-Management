namespace ProjectAndTaskManagement.Domain.Entities.Base;

public abstract class FullAuditedEntity<TKey>
{
    public TKey Id { get; set; } = default!;

    // Creation audit
    public DateTime CreationTime { get; set; } = DateTime.UtcNow;
    public Guid? CreatorId { get; set; }

    // Modification audit
    public DateTime? LastModificationTime { get; set; }
    public Guid? LastModifierId { get; set; }

    // Deletion / Soft-delete audit
    public bool IsDeleted { get; set; }
    public DateTime? DeletionTime { get; set; }
    public Guid? DeleterId { get; set; }
}
