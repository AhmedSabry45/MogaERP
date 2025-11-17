using Microsoft.EntityFrameworkCore;
using mogaERP.Domain.Entities;

namespace mogaERP.Services.Specifications
{
    public class SalesReturnSpecification : BaseSpecification<SalesReturns>
    {
        public SalesReturnSpecification(SearchRequest request, bool asNoTracking = true)
            //: base(x => !x.IsDeleted)
        {
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var term = request.SearchTerm.Trim();

                AddCriteria(x =>
                    (x.ReturnNumber != null && x.ReturnNumber.Contains(term)) ||
                    (x.Customer != null && x.Customer.Name.Contains(term))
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

            if (asNoTracking)
                ApplyAsNoTracking();

            AddIncludes();
        }

        public SalesReturnSpecification(int id)
            : base(x => x.Id == id)
        {
            AddIncludes();
        }

        private void AddIncludes()
        {
            Includes.Add(x => x.Customer);
            Includes.Add(x => x.Items);
            Includes.Add(x => x.Invoice);
            AddInclude("Items.Item");
        }
    }
}
