namespace MindTraining.Domain.Entities;

public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedOn { get; set; }

    public bool IsEnabled { get; set; } = true;

    public string Slug { get; set; } = string.Empty;

    public int OrderIndex { get; set; }

    public void SetCreated(DateTime timestamp)
    {
        CreatedOn = timestamp;
    }

    public void MarkUpdated()
    {
        UpdatedOn = DateTime.UtcNow;
    }
}

