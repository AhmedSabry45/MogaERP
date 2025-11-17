using mogaERP.Domain.Entities;
using System;
using System.Linq.Expressions;

namespace mogaERP.Domain.Specifications
{
    public class TaskManagementSpecification : BaseSpecification<TaskManagement>
    {
        public TaskManagementSpecification(
            string? status = null,
            string? priority = null,
            DateTime? startDate = null,
            DateTime? endDate = null)
        {
            if (!string.IsNullOrWhiteSpace(status))
                AddCriteria(t => t.Status == status);

            if (!string.IsNullOrWhiteSpace(priority))
                AddCriteria(t => t.Priority == priority);


            if (startDate.HasValue)
                AddCriteria(t => t.StartDate >= startDate.Value);

            if (endDate.HasValue)
                AddCriteria(t => t.EndDate <= endDate.Value);

            
            AddInclude(t => t.TaskAttachments);

            AddInclude(t => t.AssignedStaff);


            ApplyOrderBy(t => t.StartDate);
        }

       
        public void ApplyOrderByEndDateDesc()
        {
            ApplyOrderByDescending(t => t.EndDate);
        }

       
        public void ApplyPagination(int page, int pageSize)
        {
            int skip = (page - 1) * pageSize;
            base.ApplyPagination(skip, pageSize);
        }

        public void AsNoTracking()
        {
            ApplyAsNoTracking();
        }

      
        public void AddIncludeExpression(Expression<Func<TaskManagement, object>> includeExpression)
        {
            AddInclude(includeExpression);
        }
    }
}
