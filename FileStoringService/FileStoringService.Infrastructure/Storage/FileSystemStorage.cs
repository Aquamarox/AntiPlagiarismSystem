using FileStoringService.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace FileStoringService.Infrastructure.Storage
{
    public class FileSystemStorage : IFileStorage
    {
        private readonly string _uploadPath;

        public FileSystemStorage(IConfiguration configuration)
        {
            _uploadPath = configuration.GetValue<string>("Storage:UploadsPath")
                         ?? Path.Combine(Directory.GetCurrentDirectory(), "uploads");

            _ = Directory.CreateDirectory(_uploadPath);
        }

        public async Task<string> SaveFileAsync(IFormFile file, CancellationToken ct = default)
        {
            string safeName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
            string fullPath = Path.Combine(_uploadPath, safeName);

            await using FileStream stream = new(fullPath, FileMode.Create);
            await file.CopyToAsync(stream, ct);

            return fullPath;
        }

        public async Task<byte[]?> ReadFileAsync(string filePath, CancellationToken ct = default)
        {
            return File.Exists(filePath)
                ? await File.ReadAllBytesAsync(filePath, ct)
                : null;
        }
    }
}
