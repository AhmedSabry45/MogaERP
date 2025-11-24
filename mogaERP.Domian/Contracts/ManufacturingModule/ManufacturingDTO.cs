using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Contracts.ManufacturingModule;

public class GetManufacturingOrdersReportRequest
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}


public class ManufacturingOrderReportResult
{
    public string OrderNumber { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal QuantityPlanned { get; set; }
    public decimal QuantityProduced { get; set; }

    public DateTime? PlannedStartDate { get; set; }
    public DateTime? PlannedEndDate { get; set; }
    public DateTime? ActualStartDate { get; set; }
    public DateTime? ActualEndDate { get; set; }

    public string CurrentOperationName { get; set; } = string.Empty;

    public int ProgressPercentage { get; set; }
    public double TotalExpectedHours { get; set; }
    public double TotalActualHours { get; set; }
    public double TotalEfficiencyPercentage { get; set; }
    public bool IsDelayed { get; set; }

    public List<ManufacturingOrderOperationReport> Operations { get; set; } = new();
}

public class ManufacturingOrderOperationReport
{
    public string OperationName { get; set; } = string.Empty;
    public int Sequence { get; set; }
    public double ExpectedHours { get; set; }
    public double ActualHours { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public string Status { get; set; } = string.Empty;
    public int CompletionPercentage { get; set; }
    public double EfficiencyPercentage { get; set; }
    public string Notes { get; set; } = string.Empty;
}


public class GetMaterialConsumptionReportRequest
{
    public int StoreId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}


public class MaterialConsumptionReportResult
{
    public string OrderNumber { get; set; }
    public string ProductName { get; set; }
    public string StoreName { get; set; }
    public decimal TotalMaterialsCost { get; set; }
    public List<MaterialConsumptionItem> Materials { get; set; } = new();
}

public class MaterialConsumptionItem
{
    public string ItemName { get; set; }
    public string UnitName { get; set; }
    public decimal QuantityRequired { get; set; }
    public decimal QuantityEffective { get; set; }
    public decimal? LossPercentage { get; set; }
    public decimal UnitCost { get; set; }
    public decimal TotalCost { get; set; }

    public decimal ConsumptionEfficiency { get; set; }
}

public class GetOperationsReportRequest
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}

public class OperationsReportResult
{
    public string OrderNumber { get; set; }
    public string ProductName { get; set; }
    public decimal QuantityPlanned { get; set; }
    public decimal QuantityProduced { get; set; }
    public DateTime? PlannedStartDate { get; set; }
    public DateTime? PlannedEndDate { get; set; }
    public DateTime? ActualStartDate { get; set; }
    public DateTime? ActualEndDate { get; set; }
    public string CurrentOperationName { get; set; }
    public List<OperationDetail> Operations { get; set; } = new();
    public OperationsSummary Summary { get; set; } = new();

}

public class OperationDetail
{
    public string OperationName { get; set; }
    public int Sequence { get; set; }
    public double? ExpectedHours { get; set; }
    public double? ActualHours { get; set; }
    public decimal? ExpectedHoursPerUnit { get; set; }
    public decimal? ActualHoursPerUnit { get; set; }

    public DateTime? StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public string Status { get; set; }
    public decimal CompletionPercentage { get; set; }
    public decimal EfficiencyPercentage { get; set; }
    public OperationFlags Flags { get; set; } = new();
    public string Notes { get; set; }
}

public class OperationFlags
{
    public bool IsMissingTimes { get; set; }
    public bool IsZeroActualHours { get; set; }
    public bool IsHighEfficiency { get; set; }

}

public class OperationsSummary
{
    public decimal TotalExpectedHours { get; set; }
    public decimal TotalActualHours { get; set; }
    public decimal OverallEfficiencyPercentage { get; set; }
    public bool IsDelayed { get; set; }
    public decimal ProgressPercentage { get; set; }
    public decimal AverageOperationHours { get; set; }
    public decimal StdDevOperationHours { get; set; }
    public decimal OpsCount { get; set; }
    public decimal OpsCompleted { get; set; }
}

public class GetManufacturingOrderCostReportRequest
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}

public class ManufacturingOrderCostReportResult
{
    public string OrderNumber { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal QuantityPlanned { get; set; }
    public decimal QuantityProduced { get; set; }

    public decimal TotalMaterialCost { get; set; }
    public decimal TotalLaborCost { get; set; }
    public decimal TotalOperatingExpenses { get; set; }
    public decimal TotalCost => TotalMaterialCost + TotalLaborCost + TotalOperatingExpenses;

    public List<ManufacturingOrderItemCostReport> Items { get; set; } = new();
    public List<ManufacturingOrderOperationCostReport> Operations { get; set; } = new();
}

public class ManufacturingOrderItemCostReport
{
    public string ItemName { get; set; } = string.Empty;
    public decimal QuantityRequired { get; set; }
    public decimal EffectiveQuantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal TotalCost { get; set; }
}

public class ManufacturingOrderOperationCostReport
{
    public string OperationName { get; set; } = string.Empty;
    public double ExpectedHours { get; set; }
    public double ActualHours { get; set; }
    public decimal LaborCost { get; set; }
    public string Status { get; set; } = string.Empty;
}


public class GetManufacturingOrderMaterialReportRequest
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}

public class ManufacturingOrderMaterialReportResult
{
    public string OrderNumber { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal QuantityPlanned { get; set; }
    public decimal QuantityProduced { get; set; }
    public decimal TotalMaterialCost { get; set; }
    public List<MaterialReportItem> Items { get; set; } = new List<MaterialReportItem>();
}

public class MaterialReportItem
{
    public string ItemName { get; set; } = string.Empty;
    public decimal QuantityRequired { get; set; }
    public decimal EffectiveQuantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal TotalCost { get; set; }
    public decimal LossPercentage { get; set; }
    public string Notes { get; set; } = string.Empty;
}

public class GetMaterialLossReportRequest
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}
public class MaterialLossReportResult
{
    public string OrderNumber { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal QuantityPlanned { get; set; }
    public decimal QuantityProduced { get; set; }
    public decimal TotalLossCost { get; set; }
    public List<MaterialLossItem> Items { get; set; } = new List<MaterialLossItem>();
}

public class MaterialLossItem
{
    public string ItemName { get; set; } = string.Empty;
    public decimal QuantityRequired { get; set; }
    public decimal EffectiveQuantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal LostQuantity { get; set; }
    public decimal LossPercentage { get; set; }
    public decimal LossCost { get; set; }
}

