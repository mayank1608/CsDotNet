using Microsoft.EntityFrameworkCore;
using PropertyManagementAPI.Services;
using PropertyManagementAPI.Services.Interfaces;
using PropertyManagementAPI.Repositories;
using PropertyManagementAPI.Repositories.Interfaces;
using PropertyManagementAPI.Data;
using PropertyManagementAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200")
                  .AllowCredentials()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("MyPolicy",
        policy =>
        {
            policy.WithOrigins(
                    "http://localhost:4200",
                    "http://localhost:3000")
                .WithMethods("GET", "POST")
                .WithHeaders("Authorization",
                   "Content-Type");
        });
});


builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

builder.Services.AddAutoMapper(typeof(Program));

builder.Services.AddDbContext<AppDbContext>(
    options =>
        options.UseSqlServer(
            builder.Configuration
            .GetConnectionString(
                "DefaultConnection")));

builder.Services.AddScoped<IPropertyRepository, PropertyRepository>();

builder.Services.AddScoped<ILeaseRepository, LeaseRepository>();

builder.Services.AddScoped<IPropertyService, PropertyService>();

builder.Services.AddScoped<ILeaseService, LeaseService>();

builder.Services.AddTransient<ExceptionMiddleware>();
builder.Services.AddTransient<RequestTimingMiddleware>();

var app = builder.Build();

app.UseCors("AllowAngular");
app.UseCors("MyPolicy");

app.UseMiddleware<ExceptionMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();