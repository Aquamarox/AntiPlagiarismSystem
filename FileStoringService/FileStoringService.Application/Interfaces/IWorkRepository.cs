using FileStoringService.Domain.Entities;

namespace FileStoringService.Application.Interfaces
{
    /// <summary>
    /// Интерфейс репозитория работы.
    /// </summary>
    public interface IWorkRepository
    {
        Task AddAsync(Work work);
        Task<Work?> GetAsync(Guid id);
        Task<IEnumerable<Work>> ListAllAsync();
        Task SaveChangesAsync();
    }
}
