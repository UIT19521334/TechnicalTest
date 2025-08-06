using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace TechnicalTest.Infrastructure.Persistence.DbContexts;

/**
 * Lớp này được sử dụng bởi EF Core Design-Time Tools (ví dụ: khi chạy Add-Migration).
 * Nó cung cấp một cách để tạo một instance của ApplicationDbContext với chuỗi kết nối
 * được đọc từ file appsettings.json của project API.
 */
public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        string infrastructureProjectPath = AppContext.BaseDirectory;
        string apiProjectPath = Path.GetFullPath(Path.Combine(infrastructureProjectPath, "../../../TechnicalTest.Api"));

        if (!Directory.Exists(apiProjectPath))
        {
            // Nếu không tìm thấy, thử một cách khác, có thể đơn giản hơn
            apiProjectPath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "../TechnicalTest.Api"));
            if (!Directory.Exists(apiProjectPath))
            {
                throw new DirectoryNotFoundException($"Could not find the API project path. Tried searching at: {apiProjectPath}");
            }
        }

        IConfigurationRoot configuration = new ConfigurationBuilder()
            .SetBasePath(apiProjectPath) // Đặt đường dẫn cơ sở là thư mục của project API
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development"}.json", optional: true)
            .Build();

        var builder = new DbContextOptionsBuilder<ApplicationDbContext>();
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        builder.UseSqlServer(connectionString,
            sqlOptions => sqlOptions.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)
        );

        return new ApplicationDbContext(builder.Options);
    }
}