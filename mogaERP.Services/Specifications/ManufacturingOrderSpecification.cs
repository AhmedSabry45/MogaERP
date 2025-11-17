using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Services.Specifications;
public class ManufacturingOrderSpecification : BaseSpecification<ManufacturingOrder>
{
    public ManufacturingOrderSpecification(SearchRequest request, bool asNoTracking = true)
        //: base(x => !x.IsDeleted)
    {
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim();

            AddCriteria(x =>
                x.Product.ProductName.Contains(term) ||
                x.Id.ToString().Contains(term)
            );
        }

        if (!string.IsNullOrWhiteSpace(request.SortBy))
        {
            if (request.SortDescending)
                ApplyOrderByDescending(e => EF.Property<object>(e, request.SortBy));
            else
                ApplyOrderBy(e => EF.Property<object>(e, request.SortBy));
        }
        else
        {
            ApplyOrderByDescending(x => x.Id);
        }

        ApplyPagination((request.PageNumber - 1) * request.PageSize, request.PageSize);

        AddIncludes();

        if (asNoTracking)
            ApplyAsNoTracking();
    }

    public ManufacturingOrderSpecification(int id)
        : base(x => x.Id == id)
    {
        AddIncludes();
    }

    public class OperationByProductSpecification : BaseSpecification<ProductionOperationTemplate>
    {
        public OperationByProductSpecification(int productId)
            : base(x => x.ProductId == productId)
        {
            ApplyOrderBy(x => x.Sequence);
            ApplyAsNoTracking();
        }
    }

    private void AddIncludes()
    {
        AddInclude(x => x.Product);
        AddInclude(x => x.Product.Unit);
        AddInclude(x => x.ManufacturingOrderItems);
        AddInclude(x => x.DailyRestriction);
        AddInclude("ManufacturingOrderItems.Item");
        AddInclude("ManufacturingOrderItems.Unit");
    }
}