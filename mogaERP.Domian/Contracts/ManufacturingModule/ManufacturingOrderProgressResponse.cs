using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Contracts.ManufacturingModule;

public class ManufacturingOrderProgressResponse
{
    public int CurrentOperationId { get; set; }
    public int OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public DateTime? PlannedStartDate { get; set; }
    public DateTime? PlannedEndDate { get; set; }
    public string? CurrentOperationName { get; set; }
    public DateTime? CurrentOperationStartTime { get; set; }
    public DateTime? PreviousOperationEndTime { get; set; }

    public string? NextOperationName { get; set; }
    public int ProgressPercentage { get; set; }
    public string OrderStatus { get; set; } = string.Empty;
    public List<ManufacturingOrderOperationResponse> Operations { get; set; } = new();
}
