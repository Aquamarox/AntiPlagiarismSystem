using FileAnalysisService.Domain.Entities;

namespace FileAnalysisService.Application.Interfaces
{
    /// <summary>
    /// Интерфейс репозитория работы с отчётами анализа.
    /// </summary>
    public interface IReportRepository
    {
        Task AddAsync(AnalysisReport report);
        Task<List<AnalysisReport>> GetAllAsync();
        Task<List<AnalysisReport>> GetByWorkIdAsync(string workId);
        Task SaveChangesAsync();
    }
}
