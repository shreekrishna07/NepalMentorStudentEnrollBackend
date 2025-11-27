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

// 5. Swagger (Development mein dikhega)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Nepal Student Enrollment API", Version = "v1" });
});

// 6. CORS (React frontend ke liye — localhost:3000 ya tera domain)
// Program.cs mein ye pura block paste kar de (builder.Services ke andar)

// CORS - Development + Production dono ke liye ready
builder.Services.AddCors(options =>
{
    options.AddPolicy("NepalEnrollCors", policy =>
    {
        // Development mein ye allow karega
        if (builder.Environment.IsDevelopment())
        {
            policy.WithOrigins(
                    "http://localhost:3000",
                    "http://localhost:5173",
                    "http://localhost:5174",
                    "http://127.0.0.1:5173"
                )
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        }
        // Production mein sirf tera final domain allow hoga
        else
        {
            policy.WithOrigins(
                    "https://enroll.yourcollege.edu.np",   // ← YAHAN APNA FINAL DOMAIN DAAL DENA
                    "https://yourcollege.edu.np"
                )
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        }
    });
});

// 7. File Upload Size Limit (50MB max — photo + documents)
builder.Services.Configure<IISServerOptions>(options =>
{
    options.MaxRequestBodySize = 50 * 1024 * 1024; // 50 MB
});

var app = builder.Build();

// Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Nepal Student API v1"));
}

app.UseHttpsRedirection();

app.UseStaticFiles(); // ← wwwroot/uploads ke liye (photos, documents)

app.UseCors("AllowReactApp"); // ← Ye line bahut important hai React ke liye!

app.UseAuthorization();

app.MapControllers();

app.Run();