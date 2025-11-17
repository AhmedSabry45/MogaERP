using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Contracts.Reports;

public class GetSupplierPerformanceRequest
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
}

