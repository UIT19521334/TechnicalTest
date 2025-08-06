namespace TechnicalTest.Application.Interfaces;
public interface IBillCounterService { Task<(int nextBillNumber, string prefix, string suffix)> GetNextBillNumberAsync(int companyId); }