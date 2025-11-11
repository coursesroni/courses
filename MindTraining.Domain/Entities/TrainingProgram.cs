using MindTraining.Domain.Enums;

namespace MindTraining.Domain.Entities;

public class TrainingProgram : BaseEntity
{
    private readonly List<TrainingSession> _sessions = new();

    private TrainingProgram()
    {
        // EF Core requirement
    }

    public TrainingProgram(string name, TrainingIntensity intensity, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Program name must not be empty.", nameof(name));
        }

        Name = name.Trim();
        Intensity = intensity;
        Description = description?.Trim();
    }

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public TrainingIntensity Intensity { get; private set; } = TrainingIntensity.Moderate;

    public IReadOnlyCollection<TrainingSession> Sessions => _sessions.AsReadOnly();

    public TrainingSession AddSession(string title, TimeSpan duration, int order, string? description = null)
    {
        var session = new TrainingSession(Id, title, duration, order, description);
        _sessions.Add(session);
        MarkUpdated();
        return session;
    }

    public void RemoveSession(Guid sessionId)
    {
        var session = _sessions.FirstOrDefault(x => x.Id == sessionId);
        if (session is null)
        {
            return;
        }

        _sessions.Remove(session);
        MarkUpdated();
    }

    public void UpdateDetails(string name, TrainingIntensity intensity, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Program name must not be empty.", nameof(name));
        }

        Name = name.Trim();
        Intensity = intensity;
        Description = description?.Trim();
        MarkUpdated();
    }
}

