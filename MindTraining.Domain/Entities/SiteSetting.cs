namespace MindTraining.Domain.Entities;

public class SiteSetting : BaseEntity
{
    private SiteSetting()
    {
        // EF Core
    }

    public SiteSetting(string key, string value)
    {
        Key = key;
        Value = value;
        Slug = key;
    }

    public string Key { get; set; } = string.Empty;

    public string Value { get; set; } = string.Empty;

    public void UpdateValue(string value)
    {
        Value = value;
        MarkUpdated();
    }
}

