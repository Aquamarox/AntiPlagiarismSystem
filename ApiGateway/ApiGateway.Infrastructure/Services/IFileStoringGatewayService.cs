using ApiGateway.Infrastructure.Models;

namespace ApiGateway.Infrastructure.Services
{
    /// <summary>
    /// Интерфейс взаимодействия с FileStoringService через API Gateway.
    /// </summary>
    public interface IFileStoringGatewayService
    {
        /// <summary>
        /// Загружает работу студента.
        /// </summary>
        Task<FileResponseDto> UploadAsync(UploadWorkDto dto);

        /// <summary>
        /// Скачивает файл по идентификатору работы.
        /// </summary>
        Task<(byte[] Content, string FileName)> DownloadAsync(Guid workId);

        /// <summary>
        /// Получает список всех загруженных работ.
        /// </summary>
        Task<IEnumerable<WorkSummaryDto>> ListAllAsync();
    }
}
