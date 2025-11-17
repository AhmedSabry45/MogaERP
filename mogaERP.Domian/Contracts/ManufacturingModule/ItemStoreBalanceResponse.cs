using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Contracts.ManufacturingModule;

public class ItemStoreBalanceResponse
{
    public int ItemId { get; set; }
    public int StoreId { get; set; }
    public decimal AvailableQuantity { get; set; }
}
