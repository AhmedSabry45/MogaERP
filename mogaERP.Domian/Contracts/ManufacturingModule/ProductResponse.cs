using mogaERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace mogaERP.Domain.Contracts.ManufacturingModule;

public class ProductResponse
{
    public int Id { get; set; }
    public string ProductName { get; set; }
    public int UnitId { get; set; }
    public string UnitName { get; set; }
    public int? ItemId { get; set; }

    public int? GroupId { get; set; }
    public string? GroupName { get; set; }

    //public Item Item { get; set; }
    //public ItemGroup? Group { get; set; } = default!;
    public List<BillOfMaterialResponse> BillOfMaterials { get; set; } = new();
    public List<ProductionOperationResponse> Operations { get; set; } = new();
}

public class BillOfMaterialResponse
{
    public int Id { get; set; }
    public int ItemId { get; set; }
    public string ItemName { get; set; }
    public int UnitId { get; set; }
    public string? UnitName { get; set; }
    public decimal Quantity { get; set; }
    public decimal? LossPercentage { get; set; }
    public string? Notes { get; set; }
}

public class ProductionOperationResponse
{
    public int Id { get; set; }
    public string OperationName { get; set; }
    public int Sequence { get; set; }
    public double? ExpectedHours { get; set; }
}
