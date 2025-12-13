using FileAnalysisService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FileAnalysisService.Infrastructure.Persistence
{
    /// <summary>
    /// Контекст базы данных для хранения отчётов анализа.
    /// </summary>
    public class AnalysisDbContext(DbContextOptions<AnalysisDbContext> options) : DbContext(options)
    {
        public DbSet<AnalysisReport> AnalysisReports { get; set; } = default!;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            _ = modelBuilder.Entity<AnalysisReport>(entity => entity.Property(r => r.CreatedAt)
                    .HasConversion(
                        v => v.ToString("yyyy-MM-dd HH:mm:ss"),
                        v => DateTime.ParseExact(v, "yyyy-MM-dd HH:mm:ss", null)));
        }
    }
}
