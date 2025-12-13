using Microsoft.AspNetCore.Http;

namespace FileStoringService.Application.Interfaces
{
    /// <summary>
    /// Интерфейс для работы с файловым хранилищем.
    /// </summary>
    public interface IFileStorage
    {
        Task<string> SaveFileAsync(IFormFile file, CancellationToken ct = default);
        Task<byte[]?> ReadFileAsync(string filePath, CancellationToken ct = default);
    }
}
