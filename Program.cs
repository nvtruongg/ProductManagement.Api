using Microsoft.EntityFrameworkCore;
using ProductManagement.Api.Data;
using ProductManagement.Api.Mappings;
using ProductManagement.Api.Repositories;
using ProductManagement.Api.Repositories.Interfaces;
using ProductManagement.Api.Services;
using ProductManagement.Api.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// 1. Cấu hình Database (Yêu cầu 2)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDBContext>(options =>
    options.UseSqlServer(connectionString));

// 2. Đăng ký các dịch vụ (SOLID - Yêu cầu 3)
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();

// 3. Đăng ký AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// 4. Thêm dịch vụ Controller
builder.Services.AddControllers();

// Thêm dịch vụ Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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

