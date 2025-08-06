namespace TechnicalTest.Application.DTOs.Responses;

public class BillExportDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public string VendorName { get; set; }
    public int Status { get; set; }
    public string InvoiceNo { get; set; }
    public DateTime BillAt { get; set; }
    public DateTime DueAt { get; set; }
    public decimal Price { get; set; }
    public decimal DueAmount { get; set; }
    public string Currency { get; set; }
    public string Notes { get; set; }
    public decimal TotalTax { get; set; }
    public decimal SubTotal { get; set; }
}