using TechnicalTest.Application.DTOs.Requests;
using TechnicalTest.Application.DTOs.Responses;
namespace TechnicalTest.Application.Interfaces;

public interface IBillService
{
    Task<PagedResult<BillExportDto>> GetBillsForExportAsync(int companyId, GetBillsForExportRequestDto request);
    Task<BillDetailsDto?> GetBillByGuidAsync(int companyId, Guid guid);
    Task<AddBillResponseDto> AddBillAsync(int companyId, string userName, AddBillRequestDto request);
}