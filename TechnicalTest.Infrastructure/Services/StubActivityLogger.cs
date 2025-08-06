using TechnicalTest.Application.Interfaces;
namespace TechnicalTest.Infrastructure.Services;
public class StubActivityLogger : IActivityLogger
{
    public Task LogActivityAsync(int companyId, int transactionId, string transactionValue, int tableType, int actionType, int headId, string remarks, string userName)
    {
        // Giả lập việc ghi log, không làm gì cả
        Console.WriteLine($"LOG: User '{userName}' performed action '{actionType}' on '{transactionValue}'.");
        return Task.CompletedTask;
    }
}