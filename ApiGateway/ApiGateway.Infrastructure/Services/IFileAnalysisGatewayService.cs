using ApiGateway.Infrastructure.Models;

namespace ApiGateway.Infrastructure.Services
{
    /// <summary>
    /// Интерфейс взаимодействия с FileAnalysisService через API Gateway.
    /// </summary>
    public interface IFileAnalysisGatewayService
    {
        /// <summary>
        /// Получает список отчётов анализа по workId.
        /// </summary>
        Task<List<AnalysisReportDto>> GetReportsAsync(string workId);

        /// <summary>
        /// Получает PNG облако слов для работы по workId.
        /// </summary>
        Task<byte[]> GetWordCloudAsync(string workId);
    }
}
