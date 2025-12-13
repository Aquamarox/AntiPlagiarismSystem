using ApiGateway.Infrastructure.Models;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System.Text.Json;

namespace ApiGateway.Infrastructure.Services
{
    /// <summary>
    /// Сервис для работы с FileStoringService через API Gateway.
    /// </summary>
    public class FileStoringGatewayService : IFileStoringGatewayService
    {
        private readonly HttpClient _client;
        private static readonly JsonSerializerOptions JsonOptions =
        new()
        {
            PropertyNameCaseInsensitive = true
        };
        public FileStoringGatewayService(IHttpClientFactory factory, IConfiguration config)
        {
            _client = factory.CreateClient("FileStoring");
            string baseUrl = config["Services:FileStoring"] ?? "http://localhost:5008";
            _client.BaseAddress = new Uri(baseUrl);
        }

        /// <summary>
        /// Загружает работу студента в FileStoringService.
        /// </summary>
        public async Task<FileResponseDto> UploadAsync(UploadWorkDto dto)
        {
            using MultipartFormDataContent content = new()
            {
                { new StringContent(dto.StudentName), "StudentName" },
                { new StringContent(dto.AssignmentName), "AssignmentName" }
            };

            using MemoryStream ms = new();
            await dto.File.CopyToAsync(ms);
            ms.Position = 0;
            StreamContent fileContent = new(ms);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue(dto.File.ContentType);
            content.Add(fileContent, "File", dto.File.FileName);

            HttpResponseMessage response = await _client.PostAsync("/api/files", content);
            _ = response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();
            using JsonDocument doc = JsonDocument.Parse(json);
            JsonElement root = doc.RootElement;

            return new FileResponseDto
            {
                WorkId = Guid.Parse(root.GetProperty("id").GetString()!),
                StudentName = root.GetProperty("studentName").GetString()!,
                AssignmentName = root.GetProperty("assignmentName").GetString()!,
                SubmittedAt = root.GetProperty("submittedAt").GetDateTime()
            };
        }

        /// <summary>
        /// Скачивает файл работы по идентификатору.
        /// </summary>
        public async Task<(byte[] Content, string FileName)> DownloadAsync(Guid workId)
        {
            HttpResponseMessage response = await _client.GetAsync($"/api/files/{workId}");
            _ = response.EnsureSuccessStatusCode();

            byte[] data = await response.Content.ReadAsByteArrayAsync();
            string fileName = response.Content.Headers.ContentDisposition?.FileName?.Trim('"') ?? "work";
            return (data, fileName);
        }

        /// <summary>
        /// Получает список всех загруженных работ.
        /// </summary>
        public async Task<IEnumerable<WorkSummaryDto>> ListAllAsync()
        {
            HttpResponseMessage response = await _client.GetAsync("/api/files");
            _ = response.EnsureSuccessStatusCode();
            string json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<IEnumerable<WorkSummaryDto>>(json, JsonOptions)!;
        }
    }
}
