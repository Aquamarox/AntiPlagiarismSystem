using FileStoringService.Application.DTOs;
using FileStoringService.Domain.Entities;

namespace FileStoringService.Application.Interfaces
{
    public interface IFileService
    {
        Task<Work> SaveFileAsync(WorkDto dto);
        Task<Work?> GetWorkAsync(Guid id);
        Task<IEnumerable<Work>> GetAllWorksAsync();
    }
}
