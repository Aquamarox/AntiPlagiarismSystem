using FileAnalysisService.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace FileAnalysisService.Api.Controllers
{
    /// <summary>
    /// Контроллер для управления анализом файлов.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AnalysisController(IAnalysisService analysis) : ControllerBase
    {
        private readonly IAnalysisService _analysis = analysis;

        /// <summary>
        /// Запускает анализ файла.
        /// </summary>
        [HttpPost("start")]
        public async Task<IActionResult> StartAnalysis([FromBody] JsonElement body)
        {
            try
            {
                string? workId = body.GetProperty("workId").GetString();
                string? filePath = body.GetProperty("filePath").GetString();

                if (string.IsNullOrWhiteSpace(workId) || string.IsNullOrWhiteSpace(filePath))
                {
                    return BadRequest("workId and filePath are required.");
                }

                string studentName = body.TryGetProperty("studentName", out JsonElement nameProp)
                    ? nameProp.GetString() ?? "Unknown"
                    : "Unknown";

                Domain.Entities.AnalysisReport report = await _analysis.AnalyzeFileAsync(workId, studentName, filePath);

                return Ok(new
                {
                    report.WorkId,
                    report.StudentName,
                    report.IsPlagiarized,
                    report.CreatedAt
                });
            }
            catch (KeyNotFoundException ex)
            {
                return BadRequest($"Missing required field: {ex.Message}");
            }
            catch (Exception ex)
            {
                return BadRequest($"Invalid request: {ex.Message}");
            }
        }

        /// <summary>
        /// Получает отчёты анализа по workId.
        /// </summary>
        [HttpGet("{workId}")]
        public async Task<IActionResult> GetReports(string workId)
        {
            if (string.IsNullOrWhiteSpace(workId))
            {
                return BadRequest("workId is required.");
            }

            List<Application.DTOs.AnalysisReportDto> reports = await _analysis.GetReportsByWorkIdAsync(workId);
            return Ok(reports);
        }
    }
}
