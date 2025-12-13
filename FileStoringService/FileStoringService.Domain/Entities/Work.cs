namespace FileStoringService.Domain.Entities
{
    /// <summary>
    /// Сущность "Работа студента".
    /// </summary>
    public class Work
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string StudentName { get; set; } = string.Empty;
        public string AssignmentName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    }
}
