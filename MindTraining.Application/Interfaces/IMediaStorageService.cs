using System.IO;

namespace MindTraining.Application.Interfaces;

public interface IMediaStorageService
{
    Task<string> SaveAsync(Stream content, string fileName, CancellationToken cancellationToken = default);

    Task DeleteAsync(string filePath, CancellationToken cancellationToken = default);
}

