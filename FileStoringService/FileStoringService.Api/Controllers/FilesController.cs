using FileStoringService.Application.DTOs;
using FileStoringService.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FileStoringService.Api.Controllers
{
    /// <summary>
    /// Контроллер для работы с файлами: загрузка, скачивание, список.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class FilesController(IFileService fileService, IFileStorage fileStorage, ILogger<FilesController> logger) : ControllerBase
    {
        private readonly IFileService _fileService = fileService;
        private readonly IFileStorage _fileStorage = fileStorage;
        private readonly ILogger<FilesController> _logger = logger;

        /// <summary>
        /// Загружает файл студента.
        /// </summary>
        [HttpPost]
        [RequestSizeLimit(50_000_000)]
        public async Task<IActionResult> Upload([FromForm] WorkDto dto)
        {
            _logger.LogInformation("Получен запрос на загрузку файла. StudentName='{StudentName}', AssignmentName='{AssignmentName}', Файл={HasFile}",
                dto.StudentName, dto.AssignmentName, dto.File?.FileName);

            if (dto.File == null)
            {
                return BadRequest("Файл не прикреплён.");
            }
            if (string.IsNullOrWhiteSpace(dto.StudentName))
            {
                return BadRequest("StudentName обязателен.");
            }
            if (string.IsNullOrWhiteSpace(dto.AssignmentName))
            {
                return BadRequest("AssignmentName обязателен.");
            }

            try
            {
                Domain.Entities.Work work = await _fileService.SaveFileAsync(dto);
                return Ok(new
                {
                    work.Id,
                    work.StudentName,
                    work.AssignmentName,
                    work.SubmittedAt
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при сохранении файла.");
                return StatusCode(500, "Ошибка при сохранении файла.");
            }
        }

        /// <summary>
        /// Скачивает файл по ID работы.
        /// </summary>
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Download(Guid id)
        {
            Domain.Entities.Work? work = await _fileService.GetWorkAsync(id);
            if (work == null)
            {
                return NotFound();
            }

            byte[]? bytes = await _fileStorage.ReadFileAsync(work.FilePath);
            if (bytes == null)
            {
                return NotFound();
            }

            string fileName = Path.GetFileName(work.FilePath);
            return File(bytes, "application/octet-stream", fileName);
        }

        /// <summary>
        /// Получает список всех работ.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            IEnumerable<Domain.Entities.Work> works = await _fileService.GetAllWorksAsync();
            return Ok(works);
        }
    }
}