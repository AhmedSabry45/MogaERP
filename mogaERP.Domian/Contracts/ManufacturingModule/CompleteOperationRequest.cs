using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Contracts.ManufacturingModule;

public class CompleteOperationRequest
{
    public int? FinalStoreId { get; set; }
    public decimal? ActualQuantity { get; set; }
}

