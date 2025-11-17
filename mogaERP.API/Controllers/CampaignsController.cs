using Microsoft.AspNetCore.Mvc;
using mogaERP.Domain.Contracts.CRMModule.Campaigns;
using mogaERP.Domain.Interfaces.CRMModule;

namespace mogaERP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CampaignsController : BaseApiController
    {
        private readonly IContractService _contractService;
        private readonly ICampaignService _campaignService;

        public CampaignsController(IContractService contractService, ICampaignService campaignService)
        {
            _contractService = contractService;
            _campaignService = campaignService;
        }

        [HttpPost("contracts")]
        public async Task<IActionResult> CreateContract([FromBody] ClientCampaignRequest request, CancellationToken cancellationToken)
        {
            var result = await _contractService.CreateAsync(request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("contracts")]
        public async Task<IActionResult> GetAllContracts([FromQuery] SearchRequest searchRequest, CancellationToken cancellationToken)
        {
            var result = await _contractService.GetAllAsync(searchRequest, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("contracts/{id}")]
        public async Task<IActionResult> GetContractById(int id, CancellationToken cancellationToken)
        {
            var result = await _contractService.GetByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpPut("contracts/{id}")]
        public async Task<IActionResult> UpdateContract(int id, [FromBody] ClientCampaignRequest request, CancellationToken cancellationToken)
        {
            var result = await _contractService.UpdateAsync(id, request, cancellationToken);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpDelete("contracts/{id}")]
        public async Task<IActionResult> DeleteContract(int id, CancellationToken cancellationToken)
        {
            var result = await _contractService.DeleteAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpGet("contracts/{id}/campaigns")]
        public async Task<IActionResult> GetCampaignsByContract(int id, CancellationToken cancellationToken)
        {
            var result = await _contractService.GetCampaignsByContractIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }


        [HttpPost("campaigns")]
        public async Task<IActionResult> CreateCampaign([FromBody] CampaignRequest request, CancellationToken cancellationToken)
        {
            var result = await _campaignService.CreateAsync(request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPut("campaigns/{id}")]
        public async Task<IActionResult> UpdateCampaign(int id, [FromBody] CampaignRequest request, CancellationToken cancellationToken)
        {
            var result = await _campaignService.UpdateAsync(id, request, cancellationToken);
            return result.IsSuccess ? Ok(result) : NotFound(result);
        }

        [HttpDelete("campaigns/{id}")]
        public async Task<IActionResult> DeleteCampaign(int id, CancellationToken cancellationToken)
        {
            var result = await _campaignService.DeleteAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPut("campaigns/{id}/spend")]
        public async Task<IActionResult> UpdateCampaignSpend(int id, [FromBody] UpdateCampaignSpendRequest request, CancellationToken cancellationToken)
        {
            var result = await _campaignService.UpdateSpendAsync(id, request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }

        [HttpPut("campaigns/{id}/close")]
        public async Task<IActionResult> CloseCampaign(int id, [FromBody] CloseCampaignRequest request, CancellationToken cancellationToken)
        {
            var result = await _campaignService.CloseCampaignAsync(id, request, cancellationToken);
            return result.IsSuccess ? Ok(result) : BadRequest(result);
        }
    }
}
