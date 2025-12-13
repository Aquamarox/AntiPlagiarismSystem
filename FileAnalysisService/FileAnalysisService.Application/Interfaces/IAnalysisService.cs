using FileAnalysisService.Application.DTOs;
using FileAnalysisService.Domain.Entities;

namespace FileAnalysisService.Application.Interfaces
{
    public interface IAnalysisService
    {
        Task<AnalysisReport> AnalyzeFileAsync(string workId, string studentName, string filePath);
        Task<List<AnalysisReportDto>> GetReportsByWorkIdAsync(string workId);
    }
}
