using Microsoft.EntityFrameworkCore;
using TechnicalTest.Application.Features.Bills;
using TechnicalTest.Application.Interfaces; // <<== THÊM USING NÀY
using TechnicalTest.Domain.Entities;

namespace TechnicalTest.Infrastructure.Persistence.DbContexts;

// ApplicationDbContext giờ đây implement interface từ Application layer
public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Bill> Bills { get; set; }
    public DbSet<BillTransaction> BillTransactions { get; set; }
    public DbSet<BillTransactionTax> BillTransactionTaxes { get; set; }
    public DbSet<BillPaymentDetail> BillPaymentDetails { get; set; }
    public DbSet<Vendor> Vendors { get; set; }
    public DbSet<Company> Companies { get; set; }
    public DbSet<HeadTransaction> HeadTransactions { get; set; }
    public DbSet<ProductService> ProductServices { get; set; }
    public DbSet<PurchaseCounter> PurchaseCounters { get; set; }
    public DbSet<RecurringBillMap> RecurringBillMaps { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Toàn bộ nội dung của OnModelCreating giữ nguyên như cũ
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Bill>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Guid).IsUnique();
            entity.HasIndex(e => new { e.CompanyId, e.Status, e.IsArchive });

            entity.Property(e => e.Price).HasColumnType("decimal(18,4)");
            entity.Property(e => e.ExchangeRate).HasColumnType("decimal(18,4)");
            entity.Property(e => e.Currency).HasMaxLength(3);

            entity.HasOne(b => b.Vendor)
                  .WithMany()
                  .HasForeignKey(b => b.HeadTransactionVendorId)
                  .HasPrincipalKey(v => v.HeadTransactionId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(b => b.Company).WithMany().HasForeignKey(b => b.CompanyId);

        });
        modelBuilder.Entity<BillPaymentDetail>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 4)");
        });
        modelBuilder.Entity<BillTransaction>(entity =>
        {
            entity.Property(e => e.Price).HasColumnType("decimal(18,4)");
            entity.Property(e => e.Quantity).HasColumnType("decimal(18,4)");
            entity.HasOne(bt => bt.Product).WithMany().HasForeignKey(bt => bt.ProductId);
        });

        modelBuilder.Entity<BillTransactionTax>(entity =>
        {
            entity.Property(e => e.Rate).HasColumnType("decimal(18,4)");
        });

        modelBuilder.Entity<Vendor>(entity =>
        {
            entity.HasIndex(e => e.HeadTransactionId).IsUnique();
        });

        modelBuilder.Entity<RecurringBillMap>(entity => { entity.ToTable("RecurringBillMaps"); });
        SeedData(modelBuilder);
    }
    private void SeedData(ModelBuilder modelBuilder)
    {
        // Seed một Company
        modelBuilder.Entity<Company>().HasData(
            new Company { Id = 1, BusinessCurrency = "USD", OffsetUTC = 0 }
        );

        // Seed một HeadTransaction
        modelBuilder.Entity<HeadTransaction>().HasData(
            new HeadTransaction { Id = 1, CompanyId = 1, Name = "Default Vendor Head" }
        );

        // Seed một Vendor tương ứng
        modelBuilder.Entity<Vendor>().HasData(
            new Vendor { Id = 1, HeadTransactionId = 1, CompanyId = 1, VendorName = "Default Vendor", Currency = "USD" }
        );

        // Seed một Product/Service
        modelBuilder.Entity<ProductService>().HasData(
            new ProductService { Id = 1, Name = "General Service" }
        );

    }
}