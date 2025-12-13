using ApiGateway.Infrastructure.Models;

namespace ApiGateway.Infrastructure.Services
{
    public interface IFileStoringGatewayService
    {
        Task<FileResponseDto> UploadAsync(UploadWorkDto dto);
        Task<(byte[] Content, string FileName)> DownloadAsync(Guid workId);
        Task<IEnumerable<WorkSummaryDto>> ListAllAsync();
    }
}
