using Microsoft.EntityFrameworkCore;
using TechnicalTest.Application.Interfaces;
using TechnicalTest.Infrastructure.Persistence.DbContexts;
namespace TechnicalTest.Infrastructure.Services;

public class StubCurrentDateService : ICurrentDateService
{
    private readonly ApplicationDbContext _context;
    public StubCurrentDateService(ApplicationDbContext context) { _context = context; }
    public async Task<DateTime> GetBusinessCurrentDateAsync(int companyId)
    {
        // Logic gần đúng với function trong SQL
        var offset = await _context.Companies.Where(c => c.Id == companyId).Select(c => c.OffsetUTC).FirstOrDefaultAsync();
        return DateTime.UtcNow.AddMinutes(offset);
    }
}