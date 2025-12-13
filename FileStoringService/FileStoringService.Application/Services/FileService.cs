using FileStoringService.Application.DTOs;
using FileStoringService.Application.Interfaces;
using FileStoringService.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace FileStoringService.Application.Services
{
    /// <summary>
    /// Сервис работы с файлами: сохранение, получение, список всех.
    /// </summary>
    public class FileService(IWorkRepository repo, IFileStorage storage, IAnalysisQueue queue, ILogger<FileService> logger) : IFileService
    {
        private readonly IWorkRepository _repo = repo;
        private readonly IFileStorage _storage = storage;
        private readonly IAnalysisQueue _queue = queue;
        private readonly ILogger<FileService> _logger = logger;

        /// <summary>
        /// Сохраняет файл работы студента и помещает её в очередь на анализ.
        /// </summary>
        public async Task<Work> SaveFileAsync(WorkDto dto)
        {
            _logger.LogInformation("Начало сохранения работы. StudentName='{StudentName}', AssignmentName='{AssignmentName}', Файл={HasFile}",
                dto.StudentName, dto.AssignmentName, dto.File != null);

            if (dto.File == null || dto.File.Length == 0)
            {
                _logger.LogWarning("Файл не указан.");
                throw new ArgumentException("Файл обязателен.");
            }

            if (string.IsNullOrWhiteSpace(dto.StudentName) || string.IsNullOrWhiteSpace(dto.AssignmentName))
            {
                _logger.LogWarning("StudentName или AssignmentName пусты: '{StudentName}', '{AssignmentName}'",
                    dto.StudentName, dto.AssignmentName);
                throw new ArgumentException("StudentName и AssignmentName обязательны.");
            }

            string filePath = await _storage.SaveFileAsync(dto.File);
            Work work = new()
            {
                Id = Guid.NewGuid(),
                StudentName = dto.StudentName.Trim(),
                AssignmentName = dto.AssignmentName.Trim(),
                FilePath = filePath,
                SubmittedAt = DateTime.UtcNow
            };

            await _repo.AddAsync(work);
            await _repo.SaveChangesAsync();

            _logger.LogInformation("Работа сохранена: ID={Id}, StudentName='{StudentName}', AssignmentName='{AssignmentName}', FilePath='{FilePath}'",
                work.Id, work.StudentName, work.AssignmentName, work.FilePath);

            _queue.Enqueue(work);

            return work;
        }


        /// <summary>
        /// Получает работу по идентификатору.
        /// </summary>
        public async Task<Work?> GetWorkAsync(Guid id)
        {
            return await _repo.GetAsync(id);
        }

        /// <summary>
        /// Получает все работы.
        /// </summary>
        public async Task<IEnumerable<Work>> GetAllWorksAsync()
        {
            return await _repo.ListAllAsync();
        }
    }
}