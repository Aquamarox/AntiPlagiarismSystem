using FileStoringService.Application.Interfaces;
using FileStoringService.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace FileStoringService.Infrastructure.Persistence
{
    /// <summary>
    /// Репозиторий для работы с сущностью <see cref="Work"/>.
    /// </summary>
    public class WorkRepository(WorkDbContext context) : IWorkRepository
    {
        private readonly WorkDbContext _context = context;

        /// <summary>
        /// Добавляет новую работу в базу.
        /// </summary>
        /// <param name="work">Работа для добавления.</param>
        public Task AddAsync(Work work)
        {
            _ = _context.Works.Add(work);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Получает работу по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор работы.</param>
        /// <returns>Сущность <see cref="Work"/> или null.</returns>
        public async Task<Work?> GetAsync(Guid id)
        {
            return await _context.Works.FirstOrDefaultAsync(w => w.Id == id);
        }

        /// <summary>
        /// Получает все работы, отсортированные по дате отправки.
        /// </summary>
        /// <returns>Список всех работ.</returns>
        public async Task<IEnumerable<Work>> ListAllAsync()
        {
            return await _context.Works.OrderByDescending(w => w.SubmittedAt).ToListAsync();
        }

        /// <summary>
        /// Сохраняет изменения в базе данных.
        /// </summary>
        public Task SaveChangesAsync()
        {
            return _context.SaveChangesAsync();
        }
    }
}
