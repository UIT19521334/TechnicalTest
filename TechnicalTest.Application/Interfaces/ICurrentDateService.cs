namespace TechnicalTest.Application.Interfaces;
public interface ICurrentDateService { Task<DateTime> GetBusinessCurrentDateAsync(int companyId); }