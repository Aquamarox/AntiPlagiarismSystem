using Microsoft.Extensions.Hosting;
using FileStoringService.Infrastructure.Http;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;
using FileStoringService.Domain.Entities;

namespace FileStoringService.Infrastructure.Analysis
{
    /// <summary>
    /// Фоновый сервис для отправки задач на анализ файлов.
    /// </summary>
    public class AnalysisWorker(
        AnalysisBackgroundQueue queue,
        IHttpClientFactory httpClientFactory,
        ILogger<AnalysisWorker> logger) : BackgroundService
    {
        private readonly AnalysisBackgroundQueue _queue = queue;
        private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;
        private readonly ILogger<AnalysisWorker> _logger = logger;

        /// <summary>
        /// Основной цикл фонового сервиса.
        /// </summary>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("AnalysisWorker запущен.");

            while (!stoppingToken.IsCancellationRequested)
            {
                if (_queue.TryDequeue(out Work? work))
                {
                    try
                    {
                        HttpClient client = _httpClientFactory.CreateClient("AnalysisService");
                        StartAnalysisRequest request = new()
                        {
                            WorkId = work.Id.ToString(),
                            StudentName = work.StudentName,
                            FilePath = work.FilePath
                        };

                        using CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
                        cts.CancelAfter(TimeSpan.FromSeconds(10));

                        HttpResponseMessage response = await client.PostAsJsonAsync("/api/analysis/start", request, cts.Token);

                        if (!response.IsSuccessStatusCode)
                        {
                            _logger.LogWarning("Анализ вернул статус {Status} для работы {Id}", response.StatusCode, work.Id);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Ошибка вызова FileAnalysisService для работы {Id}", work.Id);
                    }
                }
                else
                {
                    await Task.Delay(500, stoppingToken);
                }
            }

            _logger.LogInformation("AnalysisWorker остановлен.");
        }
    }
}
