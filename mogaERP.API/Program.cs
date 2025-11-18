using Hangfire;
using Microsoft.Extensions.FileProviders;
using mogaERP.Domain.Interfaces.InventoryModule;
using mogaERP.Services.Hubs;
using System.Text.Json.Serialization;


OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

//builder.Services.AddOpenApi();

builder.Services.AddHttpContextAccessor();
builder.Services.AddSwaggerGen(c =>
{
    c.EnableAnnotations();
});

#region Dependency Injection

builder.Services.AddDomainModuleDependencies()
        .AddInfrastructureModuleDependencies()
        .AddServicesModuleDependencies()
        .AddApiModuleDependencies(builder.Configuration);

#endregion

#region Hangfire

builder.Services.AddHangfire(config =>
{
    config.UseSimpleAssemblyNameTypeSerializer()
          .UseRecommendedSerializerSettings()
          .UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddHangfireServer();

#endregion
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(
            "http://localhost:4200",
            "https://localhost:4200",
            "https://moga-erp.runasp.net"
        )
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();
    });
});


var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();
//}

app.UseSwagger();

app.UseSwaggerUI();

app.UseStaticFiles();

app.UseCors("AllowFrontend");

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads")),
    RequestPath = "/uploads"
});

app.UseCors();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapHub<NotificationsHub>("/hubs/notifications");

app.UseHangfireDashboard("/hangfire");

//#region Register Background Jobs

//RecurringJob.AddOrUpdate<IInventoryMonitoringService>(
//    "check-item-expiry",
//    service => service.CheckAllItemsExpiryAsync(CancellationToken.None),
//    Cron.Daily(8, 0));

//#endregion

app.Run();
