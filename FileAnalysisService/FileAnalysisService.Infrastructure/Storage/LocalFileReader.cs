using FileAnalysisService.Application.Interfaces;

namespace FileAnalysisService.Infrastructure.Storage
{
    /// <summary>
    /// Чтение текстовых файлов с локальной файловой системы.
    /// </summary>
    public class LocalFileReader : IFileReader
    {
        public Task<string> ReadTextAsync(string filePath)
        {
            return !File.Exists(filePath)
                ? throw new FileNotFoundException("File not found for analysis", filePath)
                : File.ReadAllTextAsync(filePath);
        }
    }
}
