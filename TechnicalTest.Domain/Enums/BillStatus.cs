namespace TechnicalTest.Domain.Enums;

// Enum để thay thế các số magic trong Stored Procedure
public enum BillStatus
{
    Draft = 0,
    Approved = 100,
    PartialSettled = 150,
    Settled = 200,
    Deleted = 500,

    // Các status ảo dùng để lọc
    Overdue = 1001,
    DeletedForDisplay = 2000,
    Archived = 3000
}