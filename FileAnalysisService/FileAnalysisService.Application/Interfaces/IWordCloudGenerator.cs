using FileAnalysisService.Application.DTOs;
namespace FileAnalysisService.Application.Interfaces
{
    /// <summary>
    /// Интерфейс генератора облака слов.
    /// </summary>
    public interface IWordCloudGenerator
    {
        Task<byte[]> GenerateAsync(WordCloudRequest request);
    }
}
