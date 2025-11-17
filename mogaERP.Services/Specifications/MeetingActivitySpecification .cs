using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Services.Specifications
{
    public class MeetingActivitySpecification : BaseSpecification<MeetingActivity>
    {
        public MeetingActivitySpecification(SearchRequest request, bool asNoTracking = true)
            : base(x => !x.IsDeleted)
        {
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var term = request.SearchTerm.Trim().ToLower();
                AddCriteria(x =>
                    x.Subject.ToLower().Contains(term) ||
                    (x.Description != null && x.Description.ToLower().Contains(term)) ||
                    (x.Location != null && x.Location.ToLower().Contains(term))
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
                ApplyOrderByDescending(x => x.ScheduledDate);
            }

            ApplyPagination((request.PageNumber - 1) * request.PageSize, request.PageSize);

            AddIncludes();

            if (asNoTracking)
                ApplyAsNoTracking();
        }

        public MeetingActivitySpecification(int id)
            : base(x => x.Id == id && !x.IsDeleted)
        {
            AddIncludes();
        }

        private void AddIncludes()
        {
            AddInclude(x => x.AssignedTo);
            AddInclude(x => x.Attendees);
        }
    }
}
