using mogaERP.Domain.Constants;
using System.ComponentModel.DataAnnotations.Schema;

namespace mogaERP.Domain.Entities;

[Table("PriceQuotationItems", Schema = SchemaNames.Procurement)]
public class PriceQuotationItem
{
    public int Id { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public string? Notes { get; set; }


    public int PriceQuotationId { get; set; }
    public int ItemId { get; set; }
    public Item Item { get; set; } = default!;
    public PriceQuotation PriceQuotation { get; set; } = default!;
}
