using FileAnalysisService.Application.DTOs;
namespace FileAnalysisService.Application.Interfaces
{
    public interface IWordCloudGenerator
    {
        Task<byte[]> GenerateAsync(WordCloudRequest request);
    }
}
