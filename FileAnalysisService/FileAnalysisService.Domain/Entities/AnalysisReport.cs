namespace FileAnalysisService.Domain.Entities
{
    /// <summary>
    /// Сущность отчёта анализа файла.
    /// </summary>
    public class AnalysisReport
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string WorkId { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public bool IsPlagiarized { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
