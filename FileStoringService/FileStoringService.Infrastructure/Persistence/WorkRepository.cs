using FileStoringService.Application.Interfaces;
using FileStoringService.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace FileStoringService.Infrastructure.Persistence
{
    public class WorkRepository(WorkDbContext context) : IWorkRepository
    {
        private readonly WorkDbContext _context = context;

        public Task AddAsync(Work work)
        {
            _ = _context.Works.Add(work);
            return Task.CompletedTask;
        }

        public async Task<Work?> GetAsync(Guid id)
        {
            return await _context.Works.FirstOrDefaultAsync(w => w.Id == id);
        }

        public async Task<IEnumerable<Work>> ListAllAsync()
        {
            return await _context.Works.OrderByDescending(w => w.SubmittedAt).ToListAsync();
        }

        public Task SaveChangesAsync()
        {
            return _context.SaveChangesAsync();
        }
    }
}
