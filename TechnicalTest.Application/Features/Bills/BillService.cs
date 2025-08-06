using Microsoft.EntityFrameworkCore;
using TechnicalTest.Application.DTOs.Requests;
using TechnicalTest.Application.DTOs.Responses;
using TechnicalTest.Application.Interfaces; // <<== SỬA LẠI ĐÂY
using TechnicalTest.Domain.Entities;
using TechnicalTest.Domain.Enums;

namespace TechnicalTest.Application.Features.Bills;

public class BillService : IBillService
{
    // Phụ thuộc vào interface, không phải implementation
    private readonly IApplicationDbContext _context;
    private readonly ICurrentDateService _currentDateService;
    private readonly IPlanValidationService _planValidationService;
    private readonly IBillCounterService _billCounterService;
    private readonly IActivityLogger _activityLogger;
    private readonly IBillFilterService _billFilterService;

    // Sửa constructor
    public BillService(IApplicationDbContext context, ICurrentDateService currentDateService, IPlanValidationService planValidationService, IBillCounterService billCounterService, IActivityLogger activityLogger, IBillFilterService billFilterService)
    {
        _context = context;
        _currentDateService = currentDateService;
        _planValidationService = planValidationService;
        _billCounterService = billCounterService;
        _activityLogger = activityLogger;
        _billFilterService = billFilterService;
    }

    public async Task<PagedResult<BillExportDto>> GetBillsForExportAsync(int companyId, GetBillsForExportRequestDto request)
    {
        var query = _context.Bills.AsNoTracking().Where(b => b.CompanyId == companyId);

        // Filter logic based on SP
        if (request.Status.HasValue)
        {
            var status = (BillStatus)request.Status.Value;
            switch (status)
            {
                case BillStatus.Overdue:
                    var businessDate = await _currentDateService.GetBusinessCurrentDateAsync(companyId);
                    query = query.Where(b => (b.Status == (int)BillStatus.Approved || b.Status == (int)BillStatus.PartialSettled) && b.DueAt <= businessDate && !b.IsArchive);
                    break;
                case BillStatus.DeletedForDisplay:
                    query = _billFilterService.FilterDeletedBillsWithinDays(query, request.DeletedInvoiceDisplayFor);
                    break;
                case BillStatus.Archived:
                    query = query.Where(b => b.IsArchive);
                    break;
                default:
                    query = query.Where(b => b.Status == request.Status.Value && !b.IsArchive);
                    break;
            }
        }
        else
        {
            query = query.Where(b => b.Status != (int)BillStatus.Deleted && !b.IsArchive);
        }

        if (request.VendorId.HasValue)
            query = query.Where(b => b.HeadTransactionVendorId == request.VendorId.Value);

        if (request.From.HasValue)
            query = query.Where(b => b.Created >= request.From.Value);

        if (request.To.HasValue)
            query = query.Where(b => b.Created <= request.To.Value);

        if (!string.IsNullOrEmpty(request.InvoiceNo))
            query = query.Where(b => b.InvoiceNo == request.InvoiceNo);

        if (!string.IsNullOrEmpty(request.FilterKeyword))
            query = query.Where(b => b.InvoiceNo.Contains(request.FilterKeyword) || b.Vendor.VendorName.Contains(request.FilterKeyword));

        var totalCount = await query.CountAsync();

        var result = await query
            .Include(b => b.Vendor)
            .OrderByDescending(b => b.Id)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(b => new BillExportDto
            {
                Id = b.Id,
                Guid = b.Guid,
                VendorName = b.Vendor.VendorName,
                Status = b.Status,
                InvoiceNo = b.InvoiceNo,
                BillAt = b.BillAt,
                DueAt = b.DueAt,
                Price = b.Price,
                Currency = b.Currency,
                Notes = b.Notes,
                SubTotal = b.BillTransactions.Sum(t => t.Quantity * t.Price),
                TotalTax = b.BillTransactions.SelectMany(t => t.BillTransactionTaxes).Sum(tax => (tax.BillTransaction.Quantity * tax.BillTransaction.Price) * tax.Rate / 100),
                DueAmount = b.Price - b.BillPaymentDetails.Sum(p => p.Amount)
            })
            .ToListAsync();

        return new PagedResult<BillExportDto>(result, totalCount, request.PageNumber, request.PageSize);
    }

    public async Task<BillDetailsDto?> GetBillByGuidAsync(int companyId, Guid guid)
    {
        var bill = await _context.Bills
            .AsNoTracking()
            .Include(b => b.Vendor)
            .Where(b => b.Guid == guid && b.CompanyId == companyId)
            .Select(b => new BillDetailsDto
            {
                Id = b.Id,
                Guid = b.Guid,
                Status = b.Status,
                InvoiceNo = b.InvoiceNo,
                Price = b.Price,
                IsAutoCreated = _context.RecurringBillMaps.Any(rbm => rbm.BillId == b.Id),
                DueAmount = b.Price - b.BillPaymentDetails.Sum(p => p.Amount),
                Vendor = new VendorDto
                {
                    Id = b.Vendor.Id,
                    HeadTransactionId = b.Vendor.HeadTransactionId,
                    VendorName = b.Vendor.VendorName,
                    Email = b.Vendor.Email
                }
            }).FirstOrDefaultAsync();

        if (bill == null) return null;

        bill.Transactions = await _context.BillTransactions
            .AsNoTracking()
            .Include(t => t.Product)
            .Include(t => t.BillTransactionTaxes)
            .Where(t => t.BillId == bill.Id && t.CompanyId == companyId)
            .Select(t => new BillTransactionDetailDto
            {
                Id = t.Id,
                ProductId = t.ProductId,
                ProductName = t.Product.Name,
                Description = t.Description,
                Quantity = t.Quantity,
                Price = t.Price,
                Taxes = t.BillTransactionTaxes.Select(tax => new BillTransactionTaxDto
                {
                    Id = tax.Id,
                    Name = tax.Name,
                    Rate = tax.Rate
                }).ToList()
            }).ToListAsync();

        return bill;
    }

    public async Task<AddBillResponseDto> AddBillAsync(int companyId, string userName, AddBillRequestDto request)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var planError = await _planValidationService.IsPlanAllowedAsync(companyId, 4);
            if (planError != null)
                return new AddBillResponseDto { Id = 0, ErrorState = 624, ErrorMessage = planError };

            var companyCurrency = await _context.Companies.Where(c => c.Id == companyId).Select(c => c.BusinessCurrency).FirstOrDefaultAsync();
            if (companyCurrency != request.Bill.Currency)
            {
                planError = await _planValidationService.IsPlanAllowedAsync(companyId, 24);
                if (planError != null)
                    return new AddBillResponseDto { Id = 0, ErrorState = 624, ErrorMessage = planError };
            }

            var headTransactionVendorId = request.Bill.HeadTransactionVendorId;
            if (headTransactionVendorId == null || headTransactionVendorId == 0)
            {
                if (request.NewVendor == null)
                    return new AddBillResponseDto { Id = 0, ErrorState = 400, ErrorMessage = "Vendor information is required." };

                var existingVendor = await _context.Vendors.FirstOrDefaultAsync(v => v.CompanyId == companyId && v.VendorName == request.NewVendor.VendorName);
                if (existingVendor != null)
                    return new AddBillResponseDto { Id = 0, ErrorState = 409, ErrorMessage = "Vendor already exists!" };

                var newHead = new HeadTransaction { CompanyId = companyId, Name = request.NewVendor.VendorName };
                _context.HeadTransactions.Add(newHead);
                await _context.SaveChangesAsync();

                var newVendor = new Vendor
                {
                    HeadTransactionId = newHead.Id,
                    CompanyId = companyId,
                    VendorName = request.NewVendor.VendorName,
                    Currency = request.NewVendor.Currency,
                    Email = request.NewVendor.Email,
                    AccountNumber = request.NewVendor.AccountNumber,
                };
                _context.Vendors.Add(newVendor);
                await _context.SaveChangesAsync();
                headTransactionVendorId = newHead.Id;
            }

            var counterInfo = await _billCounterService.GetNextBillNumberAsync(companyId);
            var invoiceNo = $"{counterInfo.prefix}{counterInfo.nextBillNumber}{counterInfo.suffix}";

            var bill = new Bill
            {
                CompanyId = companyId,
                HeadTransactionVendorId = headTransactionVendorId.Value,
                Status = (int)BillStatus.Draft,
                InvoiceNo = invoiceNo.ToUpper(),
                Price = request.Bill.Price,
                BillAt = request.Bill.BillAt,
                DueAt = request.Bill.DueAt,
                Currency = request.Bill.Currency,
                Notes = request.Bill.Notes,
                PoNumber = request.Bill.PoNumber,
                ExchangeRate = request.Bill.ExchangeRate
            };
            _context.Bills.Add(bill);
            await _context.SaveChangesAsync();

            foreach (var transDto in request.Transactions)
            {
                var billTransaction = new BillTransaction
                {
                    CompanyId = companyId,
                    BillId = bill.Id,
                    ProductId = transDto.ProductId,
                    Description = transDto.Description,
                    ProductTransactionHeadId = transDto.ProductTransactionHeadId,
                    Quantity = transDto.Quantity,
                    Price = transDto.Price
                };
                _context.BillTransactions.Add(billTransaction);
                await _context.SaveChangesAsync();

                foreach (var taxDto in transDto.Taxes)
                {
                    var billTax = new BillTransactionTax
                    {
                        CompanyId = companyId,
                        BillTransactionId = billTransaction.Id,
                        TransactionHeadTaxId = taxDto.TransactionHeadTaxId,
                        Name = taxDto.Name,
                        Rate = taxDto.Rate
                    };
                    _context.BillTransactionTaxes.Add(billTax);
                }
            }
            await _context.SaveChangesAsync();

            await _activityLogger.LogActivityAsync(companyId, bill.Id, invoiceNo, 400, 401, headTransactionVendorId.Value, "", userName);

            await transaction.CommitAsync();

            var createdBillDetails = await GetBillByGuidAsync(companyId, bill.Guid);

            return new AddBillResponseDto
            {
                Id = bill.Id,
                ErrorState = 200,
                ErrorMessage = "",
                CreatedBill = createdBillDetails
            };
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return new AddBillResponseDto { Id = 0, ErrorState = 500, ErrorMessage = ex.Message };
        }
    }
}
// Cần thêm class giả định này vào file để code biên dịch được
public class RecurringBillMap { public int Id { get; set; } public int BillId { get; set; } }