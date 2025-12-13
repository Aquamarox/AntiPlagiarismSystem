using Microsoft.AspNetCore.Http;

namespace ApiGateway.Infrastructure.Models
{
    public class UploadWorkDto
    {
        public string StudentName { get; set; } = string.Empty;
        public string AssignmentName { get; set; } = string.Empty;
        public IFormFile File { get; set; } = default!;
    }
}
