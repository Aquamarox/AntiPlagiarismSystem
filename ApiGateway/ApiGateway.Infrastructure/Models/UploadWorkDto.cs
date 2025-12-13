using Microsoft.AspNetCore.Http;

namespace ApiGateway.Infrastructure.Models
{
    /// <summary>
    /// DTO для отправки файла на загрузку.
    /// </summary>
    public class UploadWorkDto
    {
        public string StudentName { get; set; } = string.Empty;
        public string AssignmentName { get; set; } = string.Empty;
        public IFormFile File { get; set; } = default!;
    }
}
