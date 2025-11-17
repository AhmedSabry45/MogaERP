using Microsoft.Extensions.Logging;
using mogaERP.Domain.Contracts.CRMModule.Campaigns;
using mogaERP.Domain.Interfaces.CRMModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace mogaERP.Services.Services.CRMModule
{
    public class ContractService : IContractService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ContractService> _logger;

        public ContractService(IUnitOfWork unitOfWork, ILogger<ContractService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ApiResponse<string>> CreateAsync(ClientCampaignRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var customer = await _unitOfWork.Repository<Customer>().GetByIdAsync(request.CustomerId, cancellationToken);
                if (customer == null)
                    return ApiResponse<string>.Failure(new ErrorModel("العميل غير موجود", AppStatusCode.Failed));

                var totalValue = request.ManagementFees + request.AdsBudget;

                var entity = new ClientCampaign
                {
                    CustomerId = request.CustomerId,
                    FirstContractDate = request.FirstContractDate,
                    ContractFrom = request.ContractFrom,
                    ContractTo = request.ContractTo,

                    ManagementFees = request.ManagementFees,
                    AdsBudget = request.AdsBudget,
                    ContractValue = totalValue,
                    ResponsibleId = request.ResponsibleId,
                    SocialLinks = request.SocialLinks ?? new List<string>()
                };

                if (request.Attachments != null && request.Attachments.Any())
                {
                    entity.Attachments = request.Attachments.Select(a => new ContractAttachment
                    {
                        FileName = a.FileName,
                        FilePath = a.FilePath,
                        Size = a.Size,
                        ContentType = a.ContentType
                    }).ToList();
                }

                await _unitOfWork.Repository<ClientCampaign>().AddAsync(entity, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);
                return ApiResponse<string>.Success(AppErrors.AddSuccess, entity.Id.ToString());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Create contract failed");
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<IReadOnlyList<ClientCampaignResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var spec = new ClientCampaignSpecification(request, asNoTracking: true);
                var contracts = await _unitOfWork.Repository<ClientCampaign>().ListAsync(spec, cancellationToken);

                var result = contracts.Select(c => new ClientCampaignResponse
                {
                    Id = c.Id,
                    CustomerId = c.CustomerId,
                    CustomerName = c.Customer?.Name,
                    ContractValue = c.ContractValue,
                    FirstContractDate = c.FirstContractDate,
                    ContractFrom = c.ContractFrom,
                    ContractTo = c.ContractTo,
                    ResponsibleId = c.ResponsibleId,
                    ResponsibleName = c.Responsible != null ? c.Responsible.FullName : null,
                }).ToList();

                return ApiResponse<IReadOnlyList<ClientCampaignResponse>>.Success(AppErrors.Success, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Get contracts failed");
                return ApiResponse<IReadOnlyList<ClientCampaignResponse>>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<ClientCampaignResponse>> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                var spec = new ClientCampaignSpecification(id);
                var entity = await _unitOfWork.Repository<ClientCampaign>().GetEntityWithSpecAsync(spec, cancellationToken);
                if (entity == null)
                    return ApiResponse<ClientCampaignResponse>.Failure(AppErrors.NotFound);

                var response = new ClientCampaignResponse
                {
                    Id = entity.Id,
                    CustomerId = entity.CustomerId,
                    CustomerName = entity.Customer?.Name,
                    ContractValue = entity.ContractValue,
                    FirstContractDate = entity.FirstContractDate,
                    ContractFrom = entity.ContractFrom,
                    ContractTo = entity.ContractTo,
                    ResponsibleId = entity.ResponsibleId,
                    ResponsibleName = entity.Responsible?.FullName,
                    SocialLinks = entity.SocialLinks,
                    //Attachments = entity.Attachments
                };

                return ApiResponse<ClientCampaignResponse>.Success(AppErrors.Success, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Get contract by id failed");
                return ApiResponse<ClientCampaignResponse>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> UpdateAsync(int id, ClientCampaignRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.Repository<ClientCampaign>().GetByIdAsync(id, cancellationToken);
                if (entity == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                entity.ContractFrom = request.ContractFrom;
                entity.ContractTo = request.ContractTo;
                entity.ManagementFees = request.ManagementFees;
                entity.AdsBudget = request.AdsBudget;
                entity.ContractValue = request.ManagementFees + request.AdsBudget;
                entity.ResponsibleId = request.ResponsibleId;
                entity.SocialLinks = request.SocialLinks ?? new List<string>();
                if (request.Attachments != null && request.Attachments.Any())
                {
                    entity.Attachments = request.Attachments.Select(a => new ContractAttachment
                    {
                        FileName = a.FileName,
                        FilePath = a.FilePath,
                        Size = a.Size,
                        ContentType = a.ContentType
                    }).ToList();
                }

                _unitOfWork.Repository<ClientCampaign>().Update(entity);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Update contract failed");
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                var entity = await _unitOfWork.Repository<ClientCampaign>().GetByIdAsync(id, cancellationToken);
                if (entity == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                entity.IsDeleted = true;
                _unitOfWork.Repository<ClientCampaign>().Update(entity);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.DeleteSuccess);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Delete contract failed");
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<IReadOnlyList<CampaignResponse>>> GetCampaignsByContractIdAsync(int contractId, CancellationToken cancellationToken)
        {
            var spec = new CampaignSpecification(contractId);
            var campaigns = await _unitOfWork.Repository<Campaign>().ListAsync(spec, cancellationToken);

            var result = campaigns.Select(c => new CampaignResponse
            {
                Id = c.Id,
                Name = c.Name,
                Type = c.Type.ToString(),
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                CampaignBudgetBeforeTax = c.CampaignBudgetBeforeTax,
                CampaignBudgetAfterTax = c.CampaignBudgetAfterTax,
                SpentAmount = c.SpentAmount,
                PaidAmount = c.PaidAmount,
                RemainingAmount = c.CampaignBudgetAfterTax - c.SpentAmount
            }).ToList();

            return ApiResponse<IReadOnlyList<CampaignResponse>>.Success(AppErrors.Success, result);
        }
    }
}
