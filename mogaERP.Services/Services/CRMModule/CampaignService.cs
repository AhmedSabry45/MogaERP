using Azure.Core;
using Microsoft.Extensions.Logging;
using mogaERP.Domain.Contracts.CRMModule.Campaigns;
using mogaERP.Domain.Interfaces.CRMModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Services.Services.CRMModule;

public class CampaignService : ICampaignService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CampaignService> _logger;
    private const decimal TaxRate = 0.14m;

    public CampaignService(IUnitOfWork unitOfWork, ILogger<CampaignService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ApiResponse<string>> CreateAsync(CampaignRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var contract = await _unitOfWork.Repository<ClientCampaign>().GetByIdAsync(request.ClientCampaignId, cancellationToken);
            if (contract == null) return ApiResponse<string>.Failure(AppErrors.NotFound);

            var afterTax = Math.Round(request.CampaignBudgetBeforeTax * (1 + TaxRate), 2);

            var spec = new CampaignSpecification(request.ClientCampaignId);
            var campaigns = await _unitOfWork.Repository<Campaign>().ListAsync(spec, cancellationToken);
            var existingTotal = campaigns.Sum(x => x.CampaignBudgetAfterTax);

            if (existingTotal + afterTax > contract.ContractValue)
                return ApiResponse<string>.Failure(new ErrorModel("ميزانية الحملات بعد الضريبة ستتجاوز قيمة التعاقد", AppStatusCode.Failed));


            var entity = new Campaign
            {
                ClientCampaignId = request.ClientCampaignId,
                Name = request.Name,
                Type = request.Type,
                DailyCost = request.DailyCost,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                CampaignBudgetBeforeTax = request.CampaignBudgetBeforeTax,
                CampaignBudgetAfterTax = afterTax,
                SpentAmount = 0,
                PaidAmount = 0
            };

            await _unitOfWork.Repository<Campaign>().AddAsync(entity, cancellationToken);

            contract.CampaignsTotalAfterTax = existingTotal + afterTax;
            _unitOfWork.Repository<ClientCampaign>().Update(contract);

            await _unitOfWork.CompleteAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.AddSuccess, entity.Id.ToString());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Create campaign failed");
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }
    public async Task<ApiResponse<string>> UpdateAsync(int id, CampaignRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var campaign = await _unitOfWork.Repository<Campaign>().GetByIdAsync(id, cancellationToken);
            if (campaign == null) return ApiResponse<string>.Failure(AppErrors.NotFound);

            var afterTax = Math.Round(request.CampaignBudgetBeforeTax * (1 + TaxRate), 2);

            campaign.Name = request.Name;
            campaign.Type = request.Type;
            campaign.DailyCost = request.DailyCost;
            campaign.StartDate = request.StartDate;
            campaign.EndDate = request.EndDate;
            campaign.CampaignBudgetBeforeTax = request.CampaignBudgetBeforeTax;
            campaign.CampaignBudgetAfterTax = afterTax;

            _unitOfWork.Repository<Campaign>().Update(campaign);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Update campaign failed");
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }
    public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        try
        {
            var campaign = await _unitOfWork.Repository<Campaign>().GetByIdAsync(id, cancellationToken);
            if (campaign == null) return ApiResponse<string>.Failure(AppErrors.NotFound);

            campaign.IsDeleted = true;
            _unitOfWork.Repository<Campaign>().Update(campaign);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.DeleteSuccess);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Delete campaign failed");
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }
    public async Task<ApiResponse<string>> UpdateSpendAsync(int id, UpdateCampaignSpendRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var campaign = await _unitOfWork.Repository<Campaign>().GetByIdAsync(id, cancellationToken);
            if (campaign == null) return ApiResponse<string>.Failure(AppErrors.NotFound);

            campaign.SpentAmount += request.AdditionalSpent;
            if (request.AdditionalPaid.HasValue) campaign.PaidAmount += request.AdditionalPaid.Value;

            if (campaign.SpentAmount > campaign.CampaignBudgetAfterTax)
                return ApiResponse<string>.Failure(new ErrorModel("المصروف يتجاوز ميزانية الحملة بعد الضريبة", AppStatusCode.Failed));

            _unitOfWork.Repository<Campaign>().Update(campaign);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Update spend failed");
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<string>> CloseCampaignAsync(int id, CloseCampaignRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var campaign = await _unitOfWork.Repository<Campaign>().GetByIdAsync(id, cancellationToken);
            if (campaign == null) return ApiResponse<string>.Failure(AppErrors.NotFound);

            campaign.EndDate = request.EndDate;
            _unitOfWork.Repository<Campaign>().Update(campaign);
            await _unitOfWork.CompleteAsync(cancellationToken);
            return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Close campaign failed");
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }

    private string GenerateCampaignNumber()
    {
        return $"CMP-{DateTime.UtcNow:yyyyMMddHHmmss}";
    }
}