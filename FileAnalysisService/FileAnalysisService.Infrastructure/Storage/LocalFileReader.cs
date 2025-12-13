using FileAnalysisService.Application.Interfaces;

namespace FileAnalysisService.Infrastructure.Storage
{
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
