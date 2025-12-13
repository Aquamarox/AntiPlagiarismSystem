namespace FileStoringService.Infrastructure.Http
{
    public class StartAnalysisRequest
    {
        public string WorkId { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
    }
}
