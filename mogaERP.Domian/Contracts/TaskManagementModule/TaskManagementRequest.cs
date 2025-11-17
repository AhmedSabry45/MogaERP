using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Contracts.TaskManagementModule
{
    public class TaskManagementRequest
    {

        public string? TaskNumber { get; set; }

        public string? Title { get; set; }

        public string? Description { get; set; }

        public string? Status { get; set; }

        public string? Priority { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public List<IFormFile>? Files { get; set; }

        public List<int> AssigneeIds { get; set; } = new List<int>();

        public bool? IsRedirected { get; set; } = false;

    }
}
