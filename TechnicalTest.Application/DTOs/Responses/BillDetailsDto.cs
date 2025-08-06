namespace TechnicalTest.Application.DTOs.Responses;

public class BillDetailsDto
{
    // Bill Info
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public int Status { get; set; }
    public string InvoiceNo { get; set; }
    public decimal Price { get; set; }
    public decimal DueAmount { get; set; }
    public bool IsAutoCreated { get; set; }
    // ... các trường khác của Bill

    // Vendor Info
    public VendorDto Vendor { get; set; }

    // Transactions
    public ICollection<BillTransactionDetailDto> Transactions { get; set; }
}

public class VendorDto
{
    public int Id { get; set; }
    public int HeadTransactionId { get; set; }
    public string VendorName { get; set; }
    public string Email { get; set; }
    // ...
}

public class BillTransactionDetailDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string Description { get; set; }
    public decimal Quantity { get; set; }
    public decimal Price { get; set; }
    public ICollection<BillTransactionTaxDto> Taxes { get; set; }
}

public class BillTransactionTaxDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Rate { get; set; }
}