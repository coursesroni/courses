namespace MindTraining.Infrastructure.Storage;

public class StorageOptions
{
    public const string SectionName = "Storage";

    public string MediaRoot { get; set; } = Path.Combine(AppContext.BaseDirectory, "media");
}

