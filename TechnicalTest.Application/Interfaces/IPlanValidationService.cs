namespace TechnicalTest.Application.Interfaces;
public interface IPlanValidationService { Task<string?> IsPlanAllowedAsync(int companyId, int featureId, int moduleId = 0); }