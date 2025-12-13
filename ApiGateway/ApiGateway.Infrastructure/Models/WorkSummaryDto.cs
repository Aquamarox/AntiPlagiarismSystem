namespace ApiGateway.Infrastructure.Models
{
    public class WorkSummaryDto
    {
        public Guid Id { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string AssignmentName { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; }
    }
}
