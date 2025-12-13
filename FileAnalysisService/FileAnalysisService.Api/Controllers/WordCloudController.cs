using FileAnalysisService.Application.DTOs;
using FileAnalysisService.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FileAnalysisService.Api.Controllers
{
    /// <summary>
    /// Контроллер для генерации облака слов по тексту работы.
    /// </summary>
    [ApiController]
    [Route("api/wordcloud")]
    public class WordCloudController(
        IReportRepository reportRepo,
        IFileReader fileReader,
        IWordCloudGenerator wordCloud,
        ILogger<WordCloudController> logger) : ControllerBase
    {
        private readonly IReportRepository _reportRepo = reportRepo;
        private readonly IFileReader _fileReader = fileReader;
        private readonly IWordCloudGenerator _wordCloud = wordCloud;
        private readonly ILogger<WordCloudController> _logger = logger;

        /// <summary>
        /// Генерирует PNG облако слов для работы по workId.
        /// </summary>
        [HttpGet("{workId}")]
        public async Task<IActionResult> GetWordCloud(string workId)
        {
            if (string.IsNullOrWhiteSpace(workId))
            {
                return BadRequest("workId is required.");
            }

            List<Domain.Entities.AnalysisReport> reports =
                await _reportRepo.GetByWorkIdAsync(workId);

            if (reports == null || reports.Count == 0)
            {
                return NotFound("Work not found or not analyzed yet.");
            }

            Domain.Entities.AnalysisReport latestReport =
                reports.OrderByDescending(r => r.CreatedAt).First();

            string filePath = latestReport.FilePath;

            try
            {
                string text = await _fileReader.ReadTextAsync(filePath);

                if (string.IsNullOrWhiteSpace(text) || text.Length < 20)
                {
                    return BadRequest("Text is too short for word cloud generation.");
                }

                _logger.LogInformation(
                    "WordCloud generation started. FilePath={Path}, TextLength={Length}",
                    filePath,
                    text.Length
                );

                byte[] imageBytes = await _wordCloud.GenerateAsync(
                new WordCloudRequest
                {
                    Text = text,
                    Format = "png",
                    Width = 800,
                    Height = 600
                });

                return File(imageBytes, "image/png");
            }
            catch (FileNotFoundException)
            {
                return NotFound("Source file not found on disk.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Word cloud generation failed");
                return StatusCode(500, $"Word cloud generation failed: {ex.Message}");
            }
        }
    }
}