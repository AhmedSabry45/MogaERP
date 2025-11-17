using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
namespace mogaERP.Domain.Contracts.CRMModule.Leads
{
    public class LeadImportRequest
    {
        [Required]
        public IFormFile File { get; set; }
    }
}