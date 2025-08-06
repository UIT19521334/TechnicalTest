namespace TechnicalTest.Application.DTOs.Requests;

public class AddBillRequestDto
{
    public BillForCreationDto Bill { get; set; }
    public ICollection<BillTransactionForCreationDto> Transactions { get; set; }
    public VendorForCreationDto? NewVendor { get; set; } // Dùng khi tạo vendor mới
}

public class BillForCreationDto
{
    public int? HeadTransactionVendorId { get; set; } // Null nếu tạo vendor mới
    public decimal Price { get; set; }
    public DateTime BillAt { get; set; }
    public DateTime DueAt { get; set; }
    public string Currency { get; set; }
    public string Notes { get; set; }
    public string PoNumber { get; set; }
    public decimal ExchangeRate { get; set; }
}

public class BillTransactionForCreationDto
{
    public int ProductId { get; set; }
    public string Description { get; set; }
    public int ProductTransactionHeadId { get; set; }
    public decimal Quantity { get; set; }
    public decimal Price { get; set; }
    public ICollection<BillTransactionTaxForCreationDto> Taxes { get; set; }
}

public class BillTransactionTaxForCreationDto
{
    public int TransactionHeadTaxId { get; set; }
    public string Name { get; set; }
    public decimal Rate { get; set; }
}

public class VendorForCreationDto
{
    public string VendorName { get; set; }
    public string Email { get; set; }
    public string Currency { get; set; }
    public string AccountNumber { get; set; }
    // ... các trường khác để tạo vendor
}