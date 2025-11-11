namespace MindTraining.Domain.Entities;

public class MenuItem : BaseEntity
{
    private MenuItem()
    {
        // EF Core
    }

    public MenuItem(string titleHe, string href, string location, bool isExternal, string slug, int orderIndex)
    {
        TitleHe = titleHe;
        Href = href;
        Location = location;
        IsExternal = isExternal;
        Slug = slug;
        OrderIndex = orderIndex;
    }

    public string TitleHe { get; set; } = string.Empty;

    public string Href { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public bool IsExternal { get; set; }
}

