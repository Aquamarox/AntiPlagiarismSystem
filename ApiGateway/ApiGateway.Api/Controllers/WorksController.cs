using ApiGateway.Infrastructure.Models;
using ApiGateway.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Api.Controllers
{
    /// <summary>
    /// Контроллер для управления файлами и загрузками.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class WorksController(IFileStoringGatewayService fileService) : ControllerBase
    {
        private readonly IFileStoringGatewayService _fileService = fileService;

        /// <summary>
        /// Загрузить контрольную работу
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Upload([FromForm] UploadWorkDto dto)
        {
            try
            {
                FileResponseDto result = await _fileService.UploadAsync(dto);
                return Ok(result);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(502, $"FileStoringService error: {ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        /// <summary>
        /// Скачать файл по workId
        /// </summary>
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Download(Guid id)
        {
            try
            {
                (byte[] data, string fileName) = await _fileService.DownloadAsync(id);
                return File(data, "application/octet-stream", fileName);
            }
            catch (HttpRequestException)
            {
                return StatusCode(502, "FileStoringService unavailable");
            }
            catch (Exception)
            {
                return NotFound();
            }
        }

        /// <summary>
        /// Получить список всех загруженных работ
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> List()
        {
            try
            {
                IEnumerable<WorkSummaryDto> works = await _fileService.ListAllAsync();
                return Ok(works);
            }
            catch (HttpRequestException)
            {
                return StatusCode(502, "FileStoringService unavailable");
            }
        }
    }
}