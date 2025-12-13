using FileStoringService.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace FileStoringService.Infrastructure.Persistence
{
    /// <summary>
    /// Контекст базы данных для работы с сущностью <see cref="Work"/>.
    /// </summary>
    public class WorkDbContext(DbContextOptions<WorkDbContext> options) : DbContext(options)
    {
        public DbSet<Work> Works { get; set; } = default!;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            _ = modelBuilder.Entity<Work>(static entity => entity.Property(w => w.SubmittedAt)
                    .HasConversion(
                        v => v.ToString("yyyy-MM-dd HH:mm:ss"),
                        v => DateTime.ParseExact(v, "yyyy-MM-dd HH:mm:ss", null)));
        }
    }
}
