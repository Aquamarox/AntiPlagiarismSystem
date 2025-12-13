using ApiGateway.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Api.Controllers
{
    /// <summary>
    /// Контроллер для получения отчётов анализа и облака слов.
    /// </summary>
    [ApiController]
    [Route("api/works")]
    public class ReportsController(IFileAnalysisGatewayService analysisService) : ControllerBase
    {
        private readonly IFileAnalysisGatewayService _analysisService = analysisService;

        /// <summary>
        /// Получить отчёты по работе (антиплагиат)
        /// </summary>
        [HttpGet("{workId}/reports")]
        public async Task<IActionResult> GetReports(string workId)
        {
            if (string.IsNullOrWhiteSpace(workId))
            {
                return BadRequest("workId is required.");
            }

            try
            {
                List<Infrastructure.Models.AnalysisReportDto> reports = await _analysisService.GetReportsAsync(workId);
                return Ok(reports);
            }
            catch (HttpRequestException)
            {
                return StatusCode(502, "FileAnalysisService unavailable");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        /// <summary>
        /// Получить облако слов по работе
        /// </summary>
        [HttpGet("{workId}/wordcloud")]
        public async Task<IActionResult> GetWordCloud(string workId)
        {
            if (string.IsNullOrWhiteSpace(workId))
            {
                return BadRequest("workId is required.");
            }

            try
            {
                byte[] imageBytes = await _analysisService.GetWordCloudAsync(workId);
                return File(imageBytes, "image/png");
            }
            catch (HttpRequestException)
            {
                return StatusCode(502, "FileAnalysisService unavailable");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
