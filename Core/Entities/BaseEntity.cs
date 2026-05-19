using System;

namespace XcmTriple.Core.Entities;

public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public Guid CreatedBy { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public Guid? UpdatedBy { get; set; }
    public string UpdatedByName { get; set; } = string.Empty;
    public bool DeleteFlag { get; set; } = false;
}