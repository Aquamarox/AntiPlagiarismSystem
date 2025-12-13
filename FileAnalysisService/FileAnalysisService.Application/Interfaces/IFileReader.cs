namespace FileAnalysisService.Application.Interfaces
{
    /// <summary>
    /// Интерфейс для чтения файлов.
    /// </summary>
    public interface IFileReader
    {
        Task<string> ReadTextAsync(string filePath);
    }
}
