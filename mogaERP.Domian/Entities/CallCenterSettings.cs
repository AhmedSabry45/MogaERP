using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Entities
{
    public class CallCenterSettings : BaseEntity
    {
        public bool IsEnabled { get; set; }
        public string? IVRIntegrationUrl { get; set; }
        public int DefaultCallQueueId { get; set; }
        public string? TimeZone { get; set; }
        public string? WorkingHours { get; set; }
        public CallQueue? DefaultCallQueue { get; set; }
    }
}
