namespace TechnicalTest.Application.DTOs.Requests;

public class GetBillsForExportRequestDto
{
    public int? VendorId { get; set; }
    public int? Status { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public string? InvoiceNo { get; set; }
    public string? FilterKeyword { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public int DeletedInvoiceDisplayFor { get; set; } = 0; // Thêm tham số này
}