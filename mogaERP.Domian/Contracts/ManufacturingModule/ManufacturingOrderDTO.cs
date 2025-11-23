using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Contracts.ManufacturingModule;

public class ManufacturingOrderRequest
{
    public int ProductId { get; set; }
    public decimal RequiredQuantity { get; set; }
    public DateTime? PlannedStartDate { get; set; }
    public DateTime? PlannedEndDate { get; set; }
    public bool IsUrgent { get; set; }
    public ManufacturingOrderStatus OrderStatus { get; set; } = ManufacturingOrderStatus.Draft;
    public decimal TotalOperatingExpenses { get; set; }
    public decimal TotalLaborCost { get; set; }

    public int ProductionStoreId { get; set; }
    public List<ManufacturingOrderItemRequest> ManufacturingOrderItems { get; set; } = new();
}

public class ManufacturingOrderItemRequest
{
    public int ItemId { get; set; }
    public int UnitId { get; set; }
    public decimal QuantityRequired { get; set; }
    public decimal? LossPercentage { get; set; }
    public string? Notes { get; set; }
}

public class ManufacturingOrderResponse
{
    public int Id { get; set; }
    public string OrderNumber { get; set; }
    public string ProductName { get; set; }
    public int ProductId { get; set; }
    public string UnitName { get; set; }
    public decimal RequiredQuantity { get; set; }

    public decimal? ProducedQuantity { get; set; }

    public DateTime? PlannedStartDate { get; set; }
    public DateTime? PlannedEndDate { get; set; }
    public DateTime? ActualStartDate { get; set; }
    public DateTime? ActualEndDate { get; set; }

    public bool IsUrgent { get; set; }
    public ManufacturingOrderStatus OrderStatus { get; set; }

    public int DailyRestrictionId { get; set; }

    public string? DailyRestrictionName { get; set; }

    public List<ManufacturingOrderItemResponse> ManufacturingOrderItems { get; set; } = new();

    public List<ManufacturingOrderOperationResponse> Operations { get; set; } = new();
}

public class ManufacturingOrderItemResponse
{
    public int Id { get; set; }
    public int ItemId { get; set; }
    public string ItemName { get; set; }
    public int UnitId { get; set; }
    public string UnitName { get; set; }
    public decimal QuantityRequired { get; set; }
    public decimal QuantityEffective { get; set; }
    public decimal? LossPercentage { get; set; }
    public string? Notes { get; set; }
}

public class ManufacturingOrderOperationResponse
{
    public int Id { get; set; }
    public int OperationTemplateId { get; set; }
    public string OperationName { get; set; }
    public int Sequence { get; set; }
    public double? ExpectedHours { get; set; }
    public ManufacturingOperationStatus Status { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
}

public class BillOfMaterialWithAvailabilityResponse
{
       public int ItemId { get; set; }
    public string ItemName { get; set; }
    public int UnitId { get; set; }
    public string UnitName { get; set; }
    public decimal QuantityRequired { get; set; }
    public decimal QuantityAvailable { get; set; }
    public decimal QuantityToProcure => Math.Max(0, QuantityRequired - QuantityAvailable);
}