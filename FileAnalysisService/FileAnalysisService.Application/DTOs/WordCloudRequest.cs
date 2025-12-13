namespace FileAnalysisService.Application.DTOs
{
    public class WordCloudRequest
    {
        public string Text { get; set; } = null!;
        public int Width { get; set; } = 800;
        public int Height { get; set; } = 600;
        public string Format { get; set; } = "png";
    }
}
