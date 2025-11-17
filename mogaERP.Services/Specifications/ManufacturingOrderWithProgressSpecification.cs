using Microsoft.EntityFrameworkCore;
using mogaERP.Domain.Entities;
using mogaERP.Domain.Contracts;

namespace mogaERP.Services.Specifications.ManufacturingModule;

public class ManufacturingOrderWithProgressSpecification : BaseSpecification<ManufacturingOrder>
{
    public ManufacturingOrderWithProgressSpecification(SearchRequest request, bool asNoTracking = true)
        : base(x => !x.IsDeleted)
    {
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            AddCriteria(x =>
                (x.Product.ProductName != null && x.Product.ProductName.Contains(request.SearchTerm)) ||
                (x.OrderNumber != null && x.OrderNumber.Contains(request.SearchTerm))
            );
        }

        if (!string.IsNullOrWhiteSpace(request.SortBy))
        {
            if (request.SortDescending)
                ApplyOrderByDescending(e => EF.Property<object>(e, request.SortBy));
            else
                ApplyOrderBy(e => EF.Property<object>(e, request.SortBy));
        }

        ApplyPagination((request.PageNumber - 1) * request.PageSize, request.PageSize);

        AddInclude(x => x.Product);
        AddInclude(x => x.Operations);

        if (asNoTracking)
            ApplyAsNoTracking();

        ApplyOrderByDescending(x => x.PlannedStartDate);
    }

    public ManufacturingOrderWithProgressSpecification(int id)
        : base(x => x.Id == id)
    {
        AddInclude(x => x.Product);
        AddInclude(x => x.Operations);
    }
}
