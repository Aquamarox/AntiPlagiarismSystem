using FileAnalysisService.Application.DTOs;
using FileAnalysisService.Application.Interfaces;
using System.Text;
using System.Text.Json;

namespace FileAnalysisService.Infrastructure.Visualization
{
    /// <summary>
    /// Генерация облака слов с использованием QuickChart API.
    /// </summary>
    public class QuickChartWordCloudGenerator : IWordCloudGenerator
    {
        private readonly HttpClient _httpClient;

        public QuickChartWordCloudGenerator(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("https://quickchart.io/");
        }

        public async Task<byte[]> GenerateAsync(WordCloudRequest request)
        {
            var payload = new
            {
                text = request.Text,
                width = request.Width,
                height = request.Height,
                format = request.Format,
                backgroundColor = "white",
                fontScale = 15
            };

            string json = JsonSerializer.Serialize(payload);
            StringContent content = new(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await _httpClient.PostAsync("https://quickchart.io/wordcloud", content);
            _ = response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsByteArrayAsync();
        }
    }
}
