using Microsoft.EntityFrameworkCore;
using TechnicalTest.Application.Interfaces;
using TechnicalTest.Domain.Entities;

namespace TechnicalTest.Infrastructure.Services;

public class BillFilterService : IBillFilterService
{
    /**
     * Đây là nơi triển khai chi tiết việc lọc, sử dụng các hàm đặc thù của SQL Server.
     * Vì class này nằm trong Infrastructure, nó được phép phụ thuộc vào EF.Functions.
     */
    public IQueryable<Bill> FilterDeletedBillsWithinDays(IQueryable<Bill> query, int daysAgo)
    {
        // Sử dụng EF.Functions.DateDiffDay một cách an toàn ở đây
        return query.Where(b => b.Status == 500 /* Deleted */ &&
                                b.Deleted.HasValue &&
                                EF.Functions.DateDiffDay(b.Deleted.Value, DateTime.UtcNow) <= daysAgo);
    }
}