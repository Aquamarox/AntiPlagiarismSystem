using FileAnalysisService.Application.DTOs;
using FileAnalysisService.Domain.Entities;

namespace FileAnalysisService.Application.Interfaces
{
    /// <summary>
    /// Интерфейс сервиса анализа файлов на плагиат.
    /// </summary>
    public interface IAnalysisService
    {
        /// <summary>
        /// Выполняет анализ файла на плагиат и создаёт отчёт.
        /// </summary>
        Task<AnalysisReport> AnalyzeFileAsync(string workId, string studentName, string filePath);

        /// <summary>
        /// Получает список отчётов по идентификатору работы.
        /// </summary>
        Task<List<AnalysisReportDto>> GetReportsByWorkIdAsync(string workId);
    }
}
