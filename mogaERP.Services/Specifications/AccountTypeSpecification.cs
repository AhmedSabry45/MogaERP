using mogaERP.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace mogaERP.Services.Specifications
{
    public class AccountTypeSpecification : BaseSpecification<AccountType>
    {
        public AccountTypeSpecification(SearchRequest request, bool asNoTracking = true)
            : base(x => !x.IsDeleted)
        {
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var term = request.SearchTerm.Trim();

                AddCriteria(x =>
                    (x.NameAR != null && x.NameAR.Contains(term)) ||
                    (x.NameEN != null && x.NameEN.Contains(term))
                );
            }

            ApplyOrderBy(x => x.NameAR);

            if (asNoTracking)
                ApplyAsNoTracking();

            AddIncludes();
        }

        public AccountTypeSpecification(int id)
            : base(x => x.Id == id && !x.IsDeleted)
        {
            AddIncludes();
        }

        private void AddIncludes()
        {
           Includes.Add(x => x.Accounts);
        }
    }
}
