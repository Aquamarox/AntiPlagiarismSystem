namespace ApiGateway.Infrastructure.Models
{
    /// <summary>
    /// DTO для краткой информации о работе.
    /// </summary>
    public class WorkSummaryDto
    {
        public Guid Id { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string AssignmentName { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; }
    }
}
