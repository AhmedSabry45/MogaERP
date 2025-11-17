using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Entities
{
    public class TaskAttachment : BaseEntity
    {
        public int Id { get; set; }

        public string FileName { get; set; }

        public string FilePath { get; set; } 
        public string FileType { get; set; }
        public int TaskManagementId { get; set; }
        public TaskManagement Task { get; set; }
    }
}
