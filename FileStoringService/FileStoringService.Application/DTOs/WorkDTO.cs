using Microsoft.AspNetCore.Http;

namespace FileStoringService.Application.DTOs
{
    public class WorkDto
    {
        public string StudentName { get; set; } = string.Empty;
        public string AssignmentName { get; set; } = string.Empty;
        public IFormFile File { get; set; } = default!;
    }
}
