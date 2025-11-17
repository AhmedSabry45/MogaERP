using Microsoft.Extensions.Logging;
using mogaERP.Domain.Contracts.SalesModule.Customer;
using mogaERP.Domain.Contracts.SalesModule.SalesQuotation;
using mogaERP.Domain.Interfaces.SalesModule;

namespace mogaERP.Services.Services.SalesModule
{

    public class SalesQuotationService(IUnitOfWork unitOfWork, ILogger<SalesQuotation> logger) : ISalesQuotationService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ILogger<SalesQuotation> _logger = logger;

        public async Task<ApiResponse<QuotationToReturnResponse>> CreateAsync(SalesQuotationRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var customerExists = await _unitOfWork.Repository<Customer>()
                    .AnyAsync(x => x.Id == request.CustomerId, cancellationToken);

                if (!customerExists)
                    return ApiResponse<QuotationToReturnResponse>.Failure(AppErrors.NotFound);

                var quotation = new SalesQuotation
                {
                    QuotationNumber = await GenerateQuotationNumber(cancellationToken),
                    Date = request.QuotationDate,
                    CustomerId = request.CustomerId,
                    ValidityPeriod = request.ValidityPeriod,
                    IsTaxIncluded = request.IsTaxIncluded,
                    TaxId = request.TaxId,
                    Description = request.Description,

                    Items = request.Items.Select(i => new QuotationItem
                    {
                        ItemId = i.ItemId,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice
                    }).ToList(),

                    PaymentTerms = request.PaymentTerms.Select(p => new PaymentTerm
                    {
                        Condition = p.Condition,
                        Percentage = p.Percentage
                    }).ToList()
                };

                await _unitOfWork.Repository<SalesQuotation>().AddAsync(quotation, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                var createdQuotation = await _unitOfWork.Repository<SalesQuotation>()
                    .Query()
                    .Include(q => q.Tax)
                    .Include(q => q.Items)
                        .ThenInclude(i => i.Item)
                    .Include(q => q.Customer)
                    .Include(q => q.PaymentTerms)
                    .FirstOrDefaultAsync(q => q.Id == quotation.Id, cancellationToken);

                var taxAmount = createdQuotation.IsTaxIncluded && createdQuotation.Tax != null
                    ? createdQuotation.Subtotal * (createdQuotation.Tax.Percentage / 100)
                    : 0m;

                var totalWithTax = createdQuotation.Subtotal + taxAmount;

                var response = new QuotationToReturnResponse
                {
                    QuotationNumber = createdQuotation.QuotationNumber,
                    QuotationDate = createdQuotation.Date,
                    Description = createdQuotation.Description,
                    ValidityPeriod = createdQuotation.ValidityPeriod,
                    IsTaxIncluded = createdQuotation.IsTaxIncluded,

                    Subtotal = createdQuotation.Subtotal,
                    TaxId = createdQuotation.TaxId,
                    TaxName = createdQuotation.Tax?.Name,
                    TaxPercentage = createdQuotation.Tax?.Percentage ?? 0,
                    TaxAmount = taxAmount,
                    TotalWithTax = totalWithTax,

                    Items = createdQuotation.Items.Select(i => new SalesQuotationItemResponse
                    {
                        ItemId = i.ItemId,
                        ItemName = i.Item != null ? i.Item.Name : string.Empty,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice,
                        LineTotal = i.Quantity * i.UnitPrice
                    }).ToList(),

                    PaymentTerms = createdQuotation.PaymentTerms.Select(p => new QPaymentTermResponse
                    {
                        Condition = p.Condition,
                        Percentage = p.Percentage
                    }).ToList(),

                    CustomerData = createdQuotation.Customer != null ? new CustomerResponse
                    {
                        Id = createdQuotation.Customer.Id,
                        Name = createdQuotation.Customer.Name,
                        Address = createdQuotation.Customer.Address,
                        CommercialRegistration = createdQuotation.Customer.CommercialRegistration,
                        Email = createdQuotation.Customer.Email,
                        TaxNumber = createdQuotation.Customer.TaxNumber,
                    } : new()
                };

                return ApiResponse<QuotationToReturnResponse>.Success(AppErrors.Success, response);
            }
            catch (Exception)
            {
                return ApiResponse<QuotationToReturnResponse>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> UpdateAsync(int id, SalesQuotationRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var existing = await _unitOfWork.Repository<SalesQuotation>()
                    .Query(x => x.Id == id && !x.IsDeleted)
                    .Include(x => x.Items)
                    .Include(x => x.PaymentTerms)
                    .FirstOrDefaultAsync(cancellationToken);

                if (existing == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                existing.Date = request.QuotationDate;
                existing.CustomerId = request.CustomerId;
                existing.Description = request.Description;
                existing.ValidityPeriod = request.ValidityPeriod;
                existing.IsTaxIncluded = request.IsTaxIncluded;
                existing.TaxId = request.TaxId;

                _unitOfWork.Repository<QuotationItem>().RemoveRange(existing.Items);
                _unitOfWork.Repository<PaymentTerm>().RemoveRange(existing.PaymentTerms);

                existing.Items = request.Items.Select(i => new QuotationItem
                {
                    ItemId = i.ItemId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList();

                existing.PaymentTerms = request.PaymentTerms.Select(p => new PaymentTerm
                {
                    Condition = p.Condition,
                    Percentage = p.Percentage
                }).ToList();

                _unitOfWork.Repository<SalesQuotation>().Update(existing);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.UpdateSuccess, existing.QuotationNumber);
            }
            catch (Exception)
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var existing = await _unitOfWork.Repository<SalesQuotation>()
                    .GetByIdAsync(id, cancellationToken);

                if (existing == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                bool hasInvoice = await _unitOfWork.Repository<Invoice>()
                    .AnyAsync(x => x.QuotationId == id && !x.IsDeleted, cancellationToken);

                if (hasInvoice)
                {
                    return ApiResponse<string>.Failure(
                        new ErrorModel("لا يمكن حذف عرض السعر لأنه مرتبط بفاتورة مبيعات.", AppStatusCode.Failed)
                    );
                }

                existing.IsDeleted = !existing.IsDeleted;
                _unitOfWork.Repository<SalesQuotation>().Update(existing);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.DeleteSuccess);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting SalesQuotation with ID {QuotationId}", id);
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<PagedResponse<SalesQuotationResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var spec = new SalesQuotationSpecification(request);
                var countSpec = new SalesQuotationSpecification(request);
                countSpec.DisablePagination();

                var totalCount = await _unitOfWork.Repository<SalesQuotation>()
                    .CountBySpecAsync(countSpec, cancellationToken);

                var quotations = await _unitOfWork.Repository<SalesQuotation>().ListAsync(spec, cancellationToken);


                var data = quotations.Select(q => new SalesQuotationResponse
                {
                    Id = q.Id,
                    QuotationNumber = q.QuotationNumber,
                    QuotationDate = q.Date,
                    CustomerId = q.CustomerId,
                    CustomerName = q.Customer?.Name ?? string.Empty,
                    Description = q.Description,
                    ValidUntil = q.Date.AddDays(q.ValidityPeriod switch
                    {
                        "3Days" => 3,
                        "7Days" => 7,
                        "14Days" => 14,
                        "30Days" => 30,
                        _ => 7
                    }),
                    IsDeleted = q.IsDeleted,
                    IsTaxIncluded = q.IsTaxIncluded,
                    Subtotal = q.Items.Sum(i => i.Quantity * i.UnitPrice),
                    TaxId = q.TaxId,
                    TaxName = q.Tax?.Name,
                    TaxPercentage = q.Tax?.Percentage ?? 0,
                    TaxAmount = q.IsTaxIncluded ? 0 : (q.Items.Sum(i => i.Quantity * i.UnitPrice) * (q.Tax?.Percentage ?? 0) / 100),
                    TotalWithTax = (q.Items.Sum(i => i.Quantity * i.UnitPrice)) + (q.IsTaxIncluded ? 0 : (q.Items.Sum(i => i.Quantity * i.UnitPrice) * (q.Tax?.Percentage ?? 0) / 100)),
                    Items = q.Items.Select(i => new SalesQuotationItemResponse
                    {
                        ItemId = i.ItemId,
                        ItemName = i.Item?.Name ?? string.Empty,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice,
                        LineTotal = i.Quantity * i.UnitPrice
                    }).ToList(),
                    PaymentTerms = q.PaymentTerms.Select(p => new PaymentTermResponse
                    {
                        Condition = p.Condition,
                        Percentage = p.Percentage
                    }).ToList(),
                }).ToList();

                var pagedResponse = new PagedResponse<SalesQuotationResponse>(data, totalCount, request.PageNumber, request.PageSize);

                return ApiResponse<PagedResponse<SalesQuotationResponse>>.Success(AppErrors.Success, pagedResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching sales quotations");
                return ApiResponse<PagedResponse<SalesQuotationResponse>>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<QuotationToReturnResponse>> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                var quotation = await _unitOfWork.Repository<SalesQuotation>()
                    .Query()
                    .Where(q => q.Id == id && !q.IsDeleted)
                    .Include(q => q.Customer)
                        .ThenInclude(c => c.Account)
                    .Include(q => q.Items)
                        .ThenInclude(i => i.Item)
                    .Include(q => q.PaymentTerms)
                    .Include(q => q.Tax)
                    .FirstOrDefaultAsync(cancellationToken);

                if (quotation == null)
                    return ApiResponse<QuotationToReturnResponse>.Failure(AppErrors.NotFound);

                var response = new QuotationToReturnResponse
                {
                    QuotationNumber = quotation.QuotationNumber,
                    QuotationDate = quotation.Date,
                    Description = quotation.Description,
                    ValidityPeriod = quotation.ValidityPeriod,
                    ValidUntil = quotation.Date.AddDays(quotation.ValidityPeriod switch
                    {
                        "3Days" => 3,
                        "7Days" => 7,
                        "14Days" => 14,
                        "30Days" => 30,
                        _ => 7
                    }),
                    IsTaxIncluded = quotation.IsTaxIncluded,
                    Subtotal = quotation.Items.Sum(i => i.Quantity * i.UnitPrice),
                    TaxId = quotation.TaxId,
                    TaxName = quotation.Tax?.Name,
                    TaxPercentage = quotation.Tax?.Percentage ?? 0,
                    TaxAmount = quotation.IsTaxIncluded ? 0 : (quotation.Items.Sum(i => i.Quantity * i.UnitPrice) * (quotation.Tax?.Percentage ?? 0) / 100),
                    TotalWithTax = (quotation.Items.Sum(i => i.Quantity * i.UnitPrice)) + (quotation.IsTaxIncluded ? 0 : (quotation.Items.Sum(i => i.Quantity * i.UnitPrice) * (quotation.Tax?.Percentage ?? 0) / 100)),
                    Items = quotation.Items.Select(i => new SalesQuotationItemResponse
                    {
                        ItemId = i.ItemId,
                        ItemName = i.Item?.Name ?? string.Empty,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice,
                        LineTotal = i.Quantity * i.UnitPrice
                    }).ToList(),
                    PaymentTerms = quotation.PaymentTerms.Select(p => new QPaymentTermResponse
                    {
                        Condition = p.Condition,
                        Percentage = p.Percentage
                    }).ToList(),
                    CustomerData = quotation.Customer != null ? new CustomerResponse
                    {
                        Id = quotation.Customer.Id,
                        Name = quotation.Customer.Name,
                        Address = quotation.Customer.Address,
                        CommercialRegistration = quotation.Customer.CommercialRegistration,
                        CreditLimit = quotation.Customer.CreditLimit,
                        Email = quotation.Customer.Email,
                        PhoneNumber = quotation.Customer.PhoneNumber,
                        PaymentType = quotation.Customer.PaymentType.ToString(),
                        TaxNumber = quotation.Customer.TaxNumber,
                        AccountId = quotation.Customer.Account?.Id
                    } : new()
                };

                return ApiResponse<QuotationToReturnResponse>.Success(AppErrors.Success, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching SalesQuotation by Id {Id}", id);
                return ApiResponse<QuotationToReturnResponse>.Failure(AppErrors.TransactionFailed);
            }
        }




        private async Task<string> GenerateQuotationNumber(CancellationToken cancellationToken)
        {
            var year = DateTime.Now.Year;
            var count = await _unitOfWork.Repository<SalesQuotation>()
                .CountAsync(x => x.Date.Year == year, cancellationToken);

            return $"SQ-{year}-{(count + 1):D5}";
        }
        // To Calc the validity date based on the selected validity period
        private DateOnly CalculateValidUntil(DateOnly quotationDate, string validityPeriod)
        {
            int days = validityPeriod switch
            {
                "3Days" => 3,
                "7Days" => 7,
                "14Days" => 14,
                "30Days" => 30,
                _ => 7
            };

            return quotationDate.AddDays(days);
        }

    }
}
