using mogaERP.Domain.Contracts.SalesModule.Customer;
using mogaERP.Domain.Interfaces.SalesModule;

namespace mogaERP.Services.Services.SalesModule;
public class CustomerService(IUnitOfWork unitOfWork) : ICustomerService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<ApiResponse<string>> CreateAsync(CustomerRequest request, CancellationToken cancellationToken)
    {
        if (request.AccountId == null || request.AccountId <= 0)
        {
            return ApiResponse<string>.Failure(new ErrorModel("يجب تحديد حساب العميل من شجرة الحسابات", AppStatusCode.Failed));
        }
        var account = await _unitOfWork.Repository<AccountTree>().GetByIdAsync(request.AccountId ?? 0, cancellationToken);
        if (account == null || account.IsDeleted)
        {
            return ApiResponse<string>.Failure(new ErrorModel("الحساب المحدد غير موجود في شجرة الحسابات", AppStatusCode.NotFound));
        }
        try
        {
            var customer = new Customer
            {
                Name = request.Name,
                PaymentType = Enum.Parse<PaymentType>(request.PaymentType),
                Address = request.Address,
                AccountId = account.Id,
                CommercialRegistration = request.CommercialRegistration,
                PhoneNumber = request.PhoneNumber,
                TaxNumber = request.TaxNumber,
                CreditLimit = request.CreditLimit,
                Email = request.Email,
                
            };

            await _unitOfWork.Repository<Customer>().AddAsync(customer, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.AddSuccess, customer.Id.ToString());

        }
        catch (Exception)
        {
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }

    public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        try
        {
            var customer = await _unitOfWork.Repository<Customer>().GetByIdAsync(id, cancellationToken);

            if (customer == null)
                return ApiResponse<string>.Failure(AppErrors.NotFound);

            var hasInvoices = await _unitOfWork.Repository<Invoice>()
                .AnyAsync(i => i.CustomerId == id, cancellationToken);

            if (hasInvoices)
                return ApiResponse<string>.Failure(
                    new ErrorModel("لا يمكن حذف عميل مرتبط بفواتير", AppErrors.TransactionFailed.Status)
                );

            customer.IsDeleted = !customer.IsDeleted;

            _unitOfWork.Repository<Customer>().Update(customer);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return ApiResponse<string>.Success(
                new ErrorModel(AppErrors.DeleteSuccess.Message, AppErrors.DeleteSuccess.Status)
            );
        }
        catch (Exception)
        {
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }



    public async Task<ApiResponse<PagedResponse<CustomerResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken)
    {
        var spec = new CustomerSpecification(request);

        var totalSpec = new CustomerSpecification(request);
        totalSpec.DisablePagination();

        var customers = await _unitOfWork.Repository<Customer>().ListAsync(spec, cancellationToken);

        var customersCount = await _unitOfWork.Repository<Customer>().CountBySpecAsync(totalSpec, cancellationToken);

        var response = customers.Select(x => new CustomerResponse
        {
            Address = x.Address,

            CommercialRegistration = x.CommercialRegistration,
            TaxNumber = x.TaxNumber,
            Id = x.Id,
            CreditLimit = x.CreditLimit,
            Name = x.Name,
            PaymentType = x.PaymentType.ToString(),
            PhoneNumber = x.PhoneNumber,
            Email = x.Email,
            AccountId = x.Account?.Id,
            AccountNumber = x.Account?.AccountNumber,
            AccountName = x.Account?.NameAR ?? x.Account?.NameEN,
            CreatedOn = x.CreatedOn,
            IsDeleted = x.IsDeleted,

        }).ToList().AsReadOnly();

        var pagedResponse = new PagedResponse<CustomerResponse>(response, customersCount, request.PageNumber, request.PageSize);

        return ApiResponse<PagedResponse<CustomerResponse>>.Success(AppErrors.Success, pagedResponse);
    }

    public async Task<ApiResponse<CustomerResponse>> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var spec = new CustomerSpecification(id);

        var customer = await _unitOfWork.Repository<Customer>().GetEntityWithSpecAsync(spec, cancellationToken);

        if (customer == null)
            return ApiResponse<CustomerResponse>.Failure(AppErrors.NotFound, new CustomerResponse());

        var response = new CustomerResponse
        {
            Address = customer.Address,
            CommercialRegistration = customer.CommercialRegistration,
            TaxNumber = customer.TaxNumber,
            Id = customer.Id,
            CreditLimit = customer.CreditLimit,
            Name = customer.Name,
            PaymentType = customer.PaymentType.ToString(),
            PhoneNumber = customer.PhoneNumber,
            CreatedBy = customer.CreatedBy.UserName,
            CreatedById = customer.CreatedById,
            CreatedOn = customer.CreatedOn,
            UpdatedBy = customer.UpdatedBy != null ? customer.UpdatedBy.UserName : null,
            UpdatedById = customer.UpdatedById,
            UpdatedOn = customer.UpdatedOn,
            Email = customer.Email,

            AccountId = customer.Account?.Id,
            AccountNumber = customer.Account?.AccountNumber,
            AccountName = customer.Account?.NameAR ?? customer.Account?.NameEN,
        };

        return ApiResponse<CustomerResponse>.Success(AppErrors.Success, response);
    }

    public async Task<ApiResponse<string>> UpdateAsync(int id, CustomerRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var customer = await _unitOfWork.Repository<Customer>()
                .Query(x => x.Id == id && !x.IsDeleted).FirstOrDefaultAsync(cancellationToken);

            if (customer == null)
                return ApiResponse<string>.Failure(AppErrors.NotFound);

            customer.Name = request.Name;
            customer.TaxNumber = request.TaxNumber;
            customer.AccountId = request.AccountId;
            customer.Address = request.Address;
            customer.CommercialRegistration = request.CommercialRegistration;
            customer.PhoneNumber = request.PhoneNumber;
            customer.PaymentType = Enum.Parse<PaymentType>(request.PaymentType);
            customer.CreditLimit = request.CreditLimit;
            customer.Email = request.Email;


            _unitOfWork.Repository<Customer>().Update(customer);
            await _unitOfWork.CompleteAsync(cancellationToken);

            return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
        }
        catch (Exception)
        {
            return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
        }
    }
}
