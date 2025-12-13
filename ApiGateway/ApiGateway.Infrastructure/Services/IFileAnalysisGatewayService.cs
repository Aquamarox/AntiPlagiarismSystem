using ApiGateway.Infrastructure.Models;

namespace ApiGateway.Infrastructure.Services
{
    public interface IFileAnalysisGatewayService
    {
        Task<List<AnalysisReportDto>> GetReportsAsync(string workId);
        Task<byte[]> GetWordCloudAsync(string workId);
    }
}
