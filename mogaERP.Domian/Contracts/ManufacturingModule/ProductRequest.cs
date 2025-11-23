using mogaERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Contracts.ManufacturingModule;

public class ProductRequest
{
    public string ProductName { get; set; }
    public int UnitId { get; set; }
    public int GroupId { get; set; }
    public bool HasExpiryDate { get; set; }
    public ItemGroup? Group { get; set; } = default!;
    public List<BillOfMaterialRequest>? BillOfMaterials { get; set; }
    public List<ProductionOperationRequest>? Operations { get; set; }
}

public class BillOfMaterialRequest
{
    public int ItemId { get; set; }
    public int UnitId { get; set; }
    public decimal Quantity { get; set; }
    public decimal? LossPercentage { get; set; }
    public string? Notes { get; set; }
}
public class ProductionOperationRequest
{
    public string OperationName { get; set; }
    public int Sequence { get; set; }
    public double? ExpectedHours { get; set; }
}
