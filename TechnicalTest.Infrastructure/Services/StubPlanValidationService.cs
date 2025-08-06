using TechnicalTest.Application.Interfaces;

namespace TechnicalTest.Infrastructure.Services;

// Đây là một implementation giả (stub) để phục vụ bài test
public class StubPlanValidationService : IPlanValidationService
{
    public Task<string> IsPlanAllowedAsync(int companyId, int featureId, int moduleId = 0)
    {
        // Luôn trả về null (nghĩa là "cho phép") để logic chính có thể chạy
        return Task.FromResult<string>(null);
    }
}