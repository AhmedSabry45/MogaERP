using Microsoft.AspNetCore.Http;

namespace mogaERP.Application.Features.Attendance.Requests
{
    public class CreateAttendanceRequest
    {
        public IFormFile File { get; set; } = default!;
    }
}