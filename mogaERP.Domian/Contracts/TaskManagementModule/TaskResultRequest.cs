using Microsoft.AspNetCore.Http;

namespace mogaERP.Domain.Contracts.TaskManagementModule
{
    public class TaskResultRequest
    {
        public List<string>? TextResults { get; set; }
        public List<DateTime>? ResultDates { get; set; }
        public List<string>? ResultUsers { get; set; }
        public IFormFile? FileResult { get; set; }
    }
}
