using Microsoft.AspNetCore.Mvc;
using TechnicalTest.Application.DTOs.Requests;
using TechnicalTest.Application.Interfaces;

namespace TechnicalTest.Api.Controllers;

[ApiController]
[Route("api/companies/{companyId}/bills")]
public class BillsController : ControllerBase
{
    private readonly IBillService _billService;

    public BillsController(IBillService billService)
    {
        _billService = billService;
    }

    [HttpGet("export")]
    public async Task<IActionResult> GetForExport(int companyId, [FromQuery] GetBillsForExportRequestDto request)
    {
        var result = await _billService.GetBillsForExportAsync(companyId, request);
        return Ok(result);
    }

    [HttpGet("{guid:guid}")]
    public async Task<IActionResult> Get(int companyId, Guid guid)
    {
        var bill = await _billService.GetBillByGuidAsync(companyId, guid);
        return bill == null ? NotFound() : Ok(bill);
    }

    [HttpPost]
    public async Task<IActionResult> Add(int companyId, [FromBody] AddBillRequestDto request)
    {
        // Trong ứng dụng thực tế, userName sẽ được lấy từ context xác thực
        var userName = "TestUser";
        var response = await _billService.AddBillAsync(companyId, userName, request);

        if (response.ErrorState != 200)
        {
            // Trả về mã lỗi phù hợp
            var statusCode = response.ErrorState switch
            {
                409 => StatusCodes.Status409Conflict,
                624 => StatusCodes.Status403Forbidden,
                _ => StatusCodes.Status400BadRequest
            };
            return StatusCode(statusCode, new { response.ErrorState, response.ErrorMessage });
        }

        return CreatedAtAction(nameof(Get), new { companyId, guid = response.CreatedBill.Guid }, response.CreatedBill);
    }
}