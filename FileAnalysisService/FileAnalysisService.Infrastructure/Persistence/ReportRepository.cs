using FileAnalysisService.Application.Interfaces;
using FileAnalysisService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FileAnalysisService.Infrastructure.Persistence
{
    /// <summary>
    /// Репозиторий для работы с сущностью <see cref="AnalysisReport"/>.
    /// </summary>
    public class ReportRepository(AnalysisDbContext db) : IReportRepository
    {
        private readonly AnalysisDbContext _db = db;

        public Task AddAsync(AnalysisReport report)
        {
            _ = _db.AnalysisReports.Add(report);
            return Task.CompletedTask;
        }

        public Task<List<AnalysisReport>> GetAllAsync()
        {
            return _db.AnalysisReports.ToListAsync();
        }

        public Task<List<AnalysisReport>> GetByWorkIdAsync(string workId)
        {
            return _db.AnalysisReports.Where(r => r.WorkId == workId).ToListAsync();
        }

        public Task SaveChangesAsync()
        {
            return _db.SaveChangesAsync();
        }
    }
}
