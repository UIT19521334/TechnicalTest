namespace TechnicalTest.Domain.Entities;

public class Vendor
{
    public int Id { get; set; }
    public int HeadTransactionId { get; set; }
    public int CompanyId { get; set; }
    public string VendorName { get; set; }
    public string? Email { get; set; }
    public string Currency { get; set; }
    public string? AccountNumber { get; set; }
    // ... các trường khác nếu cần
}