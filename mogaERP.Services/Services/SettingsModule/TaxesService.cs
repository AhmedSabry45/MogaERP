using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using mogaERP.Domain.Contracts.SettingsModule;
using mogaERP.Domain.Interfaces.Common;
using mogaERP.Domain.Interfaces.SettingsModule;
using mogaERP.Services.Services.InventoryModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Services.Services.SettingsModule
{
    public class TaxService(IUnitOfWork unitOfWork, ILogger<TaxService> logger ) : ITaxServices
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ILogger<TaxService> _logger = logger;
        public async Task<ApiResponse<TaxesResponse>> CreateAsync(TaxRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var tax = new Tax
                {
                    AccountId = request.AccountId,
                    Name = request.Name,
                    Percentage = request.Percentage,
                };

                await _unitOfWork.Repository<Tax>().AddAsync(tax, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<TaxesResponse>.Success(AppErrors.Success, new());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating Tax");
                return ApiResponse<TaxesResponse>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> UpdateAsync(int id, TaxRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var tax = await _unitOfWork.Repository<Tax>().GetByIdAsync(id, cancellationToken);
                if (tax == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                tax.Name = request.Name;
                tax.Percentage = request.Percentage;
                tax.AccountId = request.AccountId;

                _unitOfWork.Repository<Tax>().Update(tax);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.UpdateSuccess, tax.Name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating Tax {Id}", id);
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var existing = await _unitOfWork.Repository<Tax>().GetByIdAsync(id, cancellationToken);
                if (existing == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);
                existing.IsDeleted = true;
                _unitOfWork.Repository<Tax>().Update(existing);

                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.DeleteSuccess);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting Tax {Id}", id);
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }


        public async Task<ApiResponse<PagedResponse<TaxesResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _unitOfWork.Repository<Tax>()
                    .Query(x => true);

                if (!string.IsNullOrWhiteSpace(request.SearchTerm))
                {
                    var term = request.SearchTerm.Trim();
                    query = query.Where(x => x.Name.Contains(term));
                }

                var totalCount = await query.CountAsync(cancellationToken);

                if (!string.IsNullOrWhiteSpace(request.SortBy))
                {
                    query = request.SortDescending
                        ? query.OrderByDescending(x => EF.Property<object>(x, request.SortBy))
                        : query.OrderBy(x => EF.Property<object>(x, request.SortBy));
                }
                else
                {
                    query = query.OrderByDescending(x => x.Id);
                }

                var data = await query
                    .Skip((request.PageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .Select(t => new TaxesResponse
                    {
                        Id = t.Id,
                        Name = t.Name,
                        Percentage = t.Percentage,
                        AccountId = t.AccountId,
                    })
                    .ToListAsync(cancellationToken);

                var pagedResponse = new PagedResponse<TaxesResponse>(data, totalCount, request.PageNumber, request.PageSize);

                return ApiResponse<PagedResponse<TaxesResponse>>.Success(AppErrors.Success, pagedResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching Taxes");
                return ApiResponse<PagedResponse<TaxesResponse>>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<TaxesResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var tax = await _unitOfWork.Repository<Tax>().GetByIdAsync(id, cancellationToken);
                if (tax == null)
                    return ApiResponse<TaxesResponse>.Failure(AppErrors.NotFound);

                return ApiResponse<TaxesResponse>.Success(AppErrors.Success, new TaxesResponse
                {
                    Id = tax.Id,
                    Name = tax.Name,
                    Percentage = tax.Percentage,
                    AccountId = tax.AccountId,
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching Tax {Id}", id);
                return ApiResponse<TaxesResponse>.Failure(AppErrors.TransactionFailed);
            }
        }
    }
}
