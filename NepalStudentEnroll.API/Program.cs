// Program.cs
using Microsoft.EntityFrameworkCore;
using NepalStudentEnroll.API.Data;
using NepalStudentEnroll.API.Repositories;
using NepalStudentEnroll.API.Services;
using NepalStudentEnroll.API.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// 1. Database Connection
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Repository & UnitOfWork
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// 3. Services
builder.Services.AddScoped<IStudentService, StudentService>();

// 4. Controllers
builder.Services.AddControllers();

// 5. Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Nepal Student Enrollment API", Version = "v1" });
});

// 6. CORS — Tera Vite Frontend (localhost:5174) ke liye
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowViteFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")   // ← Tera React/Vite URL
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // agar future mein auth/cookie use karega
    });
});

// 7. File Upload Size Limit (50MB — photos + documents ke liye)
builder.Services.Configure<IISServerOptions>(options =>
{
    options.MaxRequestBodySize = 50 * 1024 * 1024; // 50 MB
});

// 8. Kestrel limit bhi badha de (safety ke liye)
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 50 * 1024 * 1024; // 50 MB
});

var app = builder.Build();

// ==================== MIDDLEWARE PIPELINE — YE ORDER 100% SAHI HAI ====================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Nepal Student API v1"));
}

app.UseHttpsRedirection();

// SABSE IMPORTANT ORDER — CORS PEHLE, StaticFiles BAAD MEIN!
app.UseCors("AllowViteFrontend");   // ← PEHLE (CORS block nahi hoga)
app.UseStaticFiles();               // ← BAAD MEIN (wwwroot/uploads ke liye)

app.UseAuthorization();

app.MapControllers();

// ===============================================================================

app.Run();