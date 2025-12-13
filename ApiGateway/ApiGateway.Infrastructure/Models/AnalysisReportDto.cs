namespace ApiGateway.Infrastructure.Models
{
    /// <summary>
    /// DTO для отчёта анализа работы (антиплагиат).
    /// </summary>
    public class AnalysisReportDto
    {
        public string WorkId { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public bool IsPlagiarized { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
