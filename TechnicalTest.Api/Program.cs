using Microsoft.EntityFrameworkCore;
using TechnicalTest.Application.Features.Bills;
using TechnicalTest.Application.Interfaces;
using TechnicalTest.Infrastructure.Persistence.DbContexts;
using TechnicalTest.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Đăng ký DbContext cụ thể
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)
    )
);

// <<== THÊM DÒNG QUAN TRỌNG NÀY ==>>
// Khi một service yêu cầu IApplicationDbContext, DI sẽ cung cấp instance của ApplicationDbContext đã được đăng ký ở trên.
builder.Services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

// Đăng ký các services và interfaces khác
builder.Services.AddScoped<IBillService, BillService>();
builder.Services.AddScoped<ICurrentDateService, StubCurrentDateService>();
builder.Services.AddScoped<IPlanValidationService, StubPlanValidationService>();
builder.Services.AddScoped<IActivityLogger, StubActivityLogger>();
builder.Services.AddScoped<IBillCounterService, StubBillCounterService>();
builder.Services.AddScoped<IBillFilterService, BillFilterService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();