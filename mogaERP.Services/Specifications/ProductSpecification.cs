using Microsoft.EntityFrameworkCore;
using mogaERP.Domain.Entities;

namespace mogaERP.Services.Specifications.ManufacturingModule;

public class ProductSpecification : BaseSpecification<Product>
{
    public ProductSpecification(SearchRequest request, bool asNoTracking = true)
        //: base(x => !x.IsDeleted)
    {
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            AddCriteria(p => p.ProductName.Contains(request.SearchTerm));
        }

        if (!string.IsNullOrWhiteSpace(request.SortBy))
        {
            if (request.SortDescending)
                ApplyOrderByDescending(e => EF.Property<object>(e, request.SortBy));
            else
                ApplyOrderBy(e => EF.Property<object>(e, request.SortBy));
        }

        ApplyPagination((request.PageNumber - 1) * request.PageSize, request.PageSize);

        AddIncludes();

        if (asNoTracking)
            ApplyAsNoTracking();

        ApplyOrderByDescending(x => x.Id);
    }

    public ProductSpecification(int id)
        : base(x => x.Id == id)
    {
        AddIncludes();
    }

    private void AddIncludes()
    {
        AddInclude(p => p.BillOfMaterials);
        AddInclude(p => p.Operations);
        AddInclude(p => p.Item);
        AddInclude(p => p.Unit);
        AddInclude("BillOfMaterials.Item");
        AddInclude(x => x.CreatedBy);
        AddInclude(x => x.UpdatedBy);
    }
}

public class BillOfMaterialSpecification : BaseSpecification<BillOfMaterial>
{
    public BillOfMaterialSpecification(int productId, bool asNoTracking = true)
        : base(x => x.ProductId == productId && !x.IsDeleted)
    {
        AddInclude(x => x.Item);

        if (asNoTracking)
            ApplyAsNoTracking();

        ApplyOrderBy(x => x.Item.Name);
    }
}

public class ProductionOperationTemplateSpecification : BaseSpecification<ProductionOperationTemplate>
{
    public ProductionOperationTemplateSpecification(int productId, bool asNoTracking = true)
        : base(x => x.ProductId == productId)
    {
        if (asNoTracking)
            ApplyAsNoTracking();
    }
}

