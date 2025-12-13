using FileStoringService.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace FileStoringService.Infrastructure.Storage
{
    /// <summary>
    /// Сервис для сохранения и чтения файлов на файловой системе.
    /// </summary>
    public class FileSystemStorage : IFileStorage
    {
        private readonly string _uploadPath;

        public FileSystemStorage(IConfiguration configuration)
        {
            _uploadPath = configuration.GetValue<string>("Storage:UploadsPath")
                         ?? Path.Combine(Directory.GetCurrentDirectory(), "uploads");

            _ = Directory.CreateDirectory(_uploadPath);
        }

        /// <summary>
        /// Сохраняет файл и возвращает путь к нему.
        /// </summary>
        public async Task<string> SaveFileAsync(IFormFile file, CancellationToken ct = default)
        {
            string safeName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
            string fullPath = Path.Combine(_uploadPath, safeName);

            await using FileStream stream = new(fullPath, FileMode.Create);
            await file.CopyToAsync(stream, ct);

            return fullPath;
        }

        /// <summary>
        /// Читает файл по указанному пути.
        /// </summary>
        public async Task<byte[]?> ReadFileAsync(string filePath, CancellationToken ct = default)
        {
            return File.Exists(filePath)
                ? await File.ReadAllBytesAsync(filePath, ct)
                : null;
        }
    }
}
