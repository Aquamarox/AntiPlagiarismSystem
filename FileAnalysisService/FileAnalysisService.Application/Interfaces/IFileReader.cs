namespace FileAnalysisService.Application.Interfaces
{
    public interface IFileReader
    {
        Task<string> ReadTextAsync(string filePath);
    }
}
