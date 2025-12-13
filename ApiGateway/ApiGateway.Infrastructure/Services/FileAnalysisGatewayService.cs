using ApiGateway.Infrastructure.Models;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace ApiGateway.Infrastructure.Services
{
    /// <summary>
    /// Сервис для работы с FileAnalysisService через API Gateway.
    /// </summary>
    public class FileAnalysisGatewayService : IFileAnalysisGatewayService
    {
        private readonly HttpClient _client;
        private static readonly JsonSerializerOptions JsonOptions =
        new()
        {
            PropertyNameCaseInsensitive = true
        };
        public FileAnalysisGatewayService(IHttpClientFactory factory, IConfiguration config)
        {
            _client = factory.CreateClient("FileAnalysis");
            string baseUrl = config["Services:FileAnalysis"] ?? "http://localhost:5009";
            _client.BaseAddress = new Uri(baseUrl);
        }

        /// <summary>
        /// Получает список отчётов анализа по workId.
        /// </summary>
        public async Task<List<AnalysisReportDto>> GetReportsAsync(string workId)
        {
            HttpResponseMessage response = await _client.GetAsync($"/api/analysis/{workId}");
            _ = response.EnsureSuccessStatusCode();
            string json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<AnalysisReportDto>>(json, JsonOptions)!;
        }

        /// <summary>
        /// Получает PNG облако слов по workId.
        /// </summary>
        public async Task<byte[]> GetWordCloudAsync(string workId)
        {
            HttpResponseMessage response = await _client.GetAsync($"/api/wordcloud/{workId}");
            _ = response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsByteArrayAsync();
        }
    }
}
