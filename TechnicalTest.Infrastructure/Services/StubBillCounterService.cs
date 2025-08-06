using Microsoft.EntityFrameworkCore;
using TechnicalTest.Application.Interfaces;
using TechnicalTest.Domain.Entities;
using TechnicalTest.Infrastructure.Persistence.DbContexts;
namespace TechnicalTest.Infrastructure.Services;

public class StubBillCounterService : IBillCounterService
{
    private readonly ApplicationDbContext _context;
    public StubBillCounterService(ApplicationDbContext context) { _context = context; }

    public async Task<(int nextBillNumber, string prefix, string suffix)> GetNextBillNumberAsync(int companyId)
    {
        // Giả lập logic lấy số hóa đơn tiếp theo
        var counter = await _context.PurchaseCounters.FirstOrDefaultAsync(c => c.CompanyId == companyId);
        if (counter == null)
        {
            counter = new PurchaseCounter { CompanyId = companyId, BillNo = 0 };
            _context.PurchaseCounters.Add(counter);
        }
        counter.BillNo++;
        await _context.SaveChangesAsync();
        // Giả lập prefix/suffix, bạn có thể đọc từ DB nếu có bảng settings
        return (counter.BillNo, "BILL-", "");
    }
}