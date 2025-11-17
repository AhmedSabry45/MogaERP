using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Entities
{
    public class CallQueue :  BaseEntity
    {
        public string QueueName { get; set; } = string.Empty;
        public string? Description { get; set; }

    }
}
