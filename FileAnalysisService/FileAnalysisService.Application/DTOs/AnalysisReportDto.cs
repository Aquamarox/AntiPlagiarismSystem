namespace FileAnalysisService.Application.DTOs
{
    public class AnalysisReportDto
    {
        public string WorkId { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public bool IsPlagiarized { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
