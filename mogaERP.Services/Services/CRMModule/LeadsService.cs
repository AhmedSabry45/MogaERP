using mogaERP.Domain.Contracts.CRMModule.Leads;
using mogaERP.Domain.Interfaces.CRMModule;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OfficeOpenXml;


namespace mogaERP.Services.Services.CRMModule
{
    public class LeadService : ILeadService
    {
        private readonly IUnitOfWork _unitOfWork;

        public LeadService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<string>> CreateAsync(LeadRequest request, CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.PhoneNumber) || string.IsNullOrWhiteSpace(request.CompanyName))
                    return ApiResponse<string>.Failure(new ErrorModel("الرجاء إدخال اسم الشركة ورقم الهاتف", AppStatusCode.Failed));

                var exists = await _unitOfWork.Repository<Leads>()
                    .AnyAsync(x => x.PhoneNumber == request.PhoneNumber && !x.IsDeleted, cancellationToken);

                if (exists)
                    return ApiResponse<string>.Failure(new ErrorModel("الليد مسجل مسبقاً", AppStatusCode.Conflict));

                var lead = new Leads
                {
                    LeadStatus = LeadStatus.Pending,
                    BusinessDomain = request.BusinessDomain,
                    NationalId = request.NationalId,
                    PhoneNumber = request.PhoneNumber,
                    Email = request.Email,
                    CompanyName = request.CompanyName,
                    OwnerId = request.OwnerId,
                    Source = request.Source,
                    LegalName = request.LegalName,
                    LegalNameAr = request.LegalNameAr,
                    AddressLine = request.AddressLine,
                    City = request.City,
                    Country = request.Country,
                };

                await _unitOfWork.Repository<Leads>().AddAsync(lead, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.AddSuccess, lead.Id.ToString());
            }
            catch (Exception)
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<IReadOnlyList<LeadResponse>>> GetAllAsync(SearchRequest searchRequest, CancellationToken cancellationToken)
        {
            try
            {
                var query = _unitOfWork.Repository<Leads>().Query(x => !x.IsDeleted);

                if (!string.IsNullOrWhiteSpace(searchRequest.SearchTerm))
                {
                    string search = searchRequest.SearchTerm.ToLower();
                    query = query.Where(x =>
                        x.CompanyName.ToLower().Contains(search) ||
                        x.PhoneNumber.Contains(search) ||
                        x.Email.ToLower().Contains(search));
                }

                var leads = await query.ToListAsync(cancellationToken);

                var responses = leads.Select(l => new LeadResponse
                {
                    Id = l.Id,
                    CompanyName = l.CompanyName,
                    PhoneNumber = l.PhoneNumber,
                    Email = l.Email,
                    City = l.City,
                    Country = l.Country,
                    Source = l.Source,
                    LeadStatus = l.LeadStatus,
                }).ToList();

                return ApiResponse<IReadOnlyList<LeadResponse>>.Success(AppErrors.Success, responses);
            }
            catch (Exception)
            {
                return ApiResponse<IReadOnlyList<LeadResponse>>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<LeadResponse>> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                var lead = await _unitOfWork.Repository<Leads>()
                    .Query(x => x.Id == id && !x.IsDeleted)
                    .FirstOrDefaultAsync(cancellationToken);

                if (lead == null)
                    return ApiResponse<LeadResponse>.Failure(AppErrors.NotFound);

                var response = new LeadResponse
                {
                    Id = lead.Id,
                    CompanyName = lead.CompanyName,
                    PhoneNumber = lead.PhoneNumber,
                    Email = lead.Email,
                    Source = lead.Source,
                    LeadStatus = lead.LeadStatus,
                    City = lead.City,
                    Country = lead.Country
                };

                return ApiResponse<LeadResponse>.Success(AppErrors.Success, response);
            }
            catch (Exception)
            {
                return ApiResponse<LeadResponse>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> UpdateStatusAsync(int id, LeadStatus newStatus, CancellationToken cancellationToken)
        {
            try
            {
                var lead = await _unitOfWork.Repository<Leads>().GetByIdAsync(id, cancellationToken);
                if (lead == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                lead.LeadStatus = newStatus;

                if (newStatus == LeadStatus.Approved)
                {
                    var customer = new Customer
                    {
                        Name = lead.CompanyName,
                        Email = lead.Email,
                        PhoneNumber = lead.PhoneNumber,
                        Address = lead.AddressLine,
                    };
                    await _unitOfWork.Repository<Customer>().AddAsync(customer, cancellationToken);

                    lead.IsConverted = true;
                }
                else if (newStatus == LeadStatus.Rejected)
                {
                    var followUp = new FollowUpActivity
                    {
                        Subject = $"متابعة مع {lead.CompanyName}",
                        Description = $"تم رفض الليد {lead.CompanyName}، سيتم المتابعة لاحقًا.",
                        RelatedToId = lead.Id,
                        RelatedToType = nameof(Leads),
                        FollowUpDate = DateTime.UtcNow.AddDays(7),
                        NextAction = "محاولة تواصل لاحقة",
                        ScheduledDate = DateTime.UtcNow,
                        Status = ActivityStatus.Scheduled
                    };

                    await _unitOfWork.Repository<FollowUpActivity>().AddAsync(followUp, cancellationToken);

                    lead.IsConverted = true;
                }

                _unitOfWork.Repository<Leads>().Update(lead);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.UpdateSuccess);
            }
            catch (Exception)
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<string>> ImportFromExcelAsync(Stream excelFile, CancellationToken cancellationToken)
        {
            try
            {
                //OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
                //ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                using var package = new ExcelPackage(excelFile);
                var worksheet = package.Workbook.Worksheets.FirstOrDefault();

                if (worksheet == null || worksheet.Dimension == null)
                    return ApiResponse<string>.Failure(new ErrorModel("ملف Excel فارغ أو غير صالح", AppStatusCode.Failed));

                var rowCount = worksheet.Dimension.Rows;
                if (rowCount < 2)
                    return ApiResponse<string>.Failure(new ErrorModel("لا توجد بيانات في الملف", AppStatusCode.Failed));

                var leads = new List<Leads>();

                for (int row = 2; row <= rowCount; row++)
                {
                    if (string.IsNullOrWhiteSpace(worksheet.Cells[row, 1].Text) &&
                        string.IsNullOrWhiteSpace(worksheet.Cells[row, 2].Text))
                        continue;

                    var lead = new Leads
                    {
                        LeadStatus = Enum.TryParse<LeadStatus>(worksheet.Cells[row, 7].Text, true, out var status)
                            ? status
                            : LeadStatus.Pending,
                        CompanyName = worksheet.Cells[row, 1].Text?.Trim(),
                        PhoneNumber = worksheet.Cells[row, 2].Text?.Trim(),
                        Email = worksheet.Cells[row, 3].Text?.Trim(),
                        Source = worksheet.Cells[row, 4].Text?.Trim(),
                        City = worksheet.Cells[row, 5].Text?.Trim(),
                        Country = worksheet.Cells[row, 6].Text?.Trim(),
                    };

                    leads.Add(lead);
                }

                if (!leads.Any())
                    return ApiResponse<string>.Failure(new ErrorModel("لم يتم العثور على أي بيانات صالحة في الملف", AppStatusCode.Failed));

                await _unitOfWork.Repository<Leads>().AddRangeAsync(leads, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.AddSuccess, $"{leads.Count} leads imported successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Import error: " + ex.Message);
                return ApiResponse<string>.Failure(new ErrorModel(ex.Message, AppStatusCode.Failed));
            }
        }
        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                var lead = await _unitOfWork.Repository<Leads>().GetByIdAsync(id, cancellationToken);
                if (lead == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                lead.IsDeleted = true;

                _unitOfWork.Repository<Leads>().Update(lead);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.DeleteSuccess);
            }
            catch (Exception)
            {
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }
    }
}
