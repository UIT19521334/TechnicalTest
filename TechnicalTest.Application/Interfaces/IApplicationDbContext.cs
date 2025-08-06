using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using TechnicalTest.Application.Features.Bills; // Do RecurringBillMap nằm trong namespace này
using TechnicalTest.Domain.Entities;

namespace TechnicalTest.Application.Interfaces;

public interface IApplicationDbContext
{
    // Định nghĩa các DbSet mà Application layer cần sử dụng
    DbSet<Bill> Bills { get; }
    DbSet<BillTransaction> BillTransactions { get; }
    DbSet<BillTransactionTax> BillTransactionTaxes { get; }
    DbSet<BillPaymentDetail> BillPaymentDetails { get; }
    DbSet<Vendor> Vendors { get; }
    DbSet<Company> Companies { get; }
    DbSet<HeadTransaction> HeadTransactions { get; }
    DbSet<ProductService> ProductServices { get; }
    DbSet<PurchaseCounter> PurchaseCounters { get; }
    DbSet<RecurringBillMap> RecurringBillMaps { get; }

    // Cung cấp quyền truy cập vào Database API để dùng transaction
    DatabaseFacade Database { get; }

    // Cần phương thức này để Application layer có thể yêu cầu lưu thay đổi
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}