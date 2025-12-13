namespace ApiGateway.Infrastructure.Models
{
    /// <summary>
    /// DTO для ответа при загрузке файла.
    /// </summary>
    public class FileResponseDto
    {
        public Guid WorkId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string AssignmentName { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; }
    }
}
