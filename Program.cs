using OTP.Services;
using OTP.Services.Interface;
using OTP.Middleware;
using Serilog;
using Microsoft.OpenApi.Models;
using Microsoft.OpenApi;
using OTP.Data;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<EazybankContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


// -------------------------
// 1?? Configure Serilog
// -------------------------
Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .WriteTo.Console() // logs to console
    .WriteTo.File(
        path: "logs/otp_app_log.txt",      // log file location
        rollingInterval: RollingInterval.Day, // new file per day
        retainedFileCountLimit: 30,         // keep last 30 files
        outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}"
    )
    .MinimumLevel.Debug()
    .CreateLogger();

builder.Host.UseSerilog();

// -------------------------
// 2?? Add Services
// -------------------------
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null; // <-- preserves PascalCase
    });

builder.Services.AddHttpClient();

// Register your working Email and SMS services
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<ISmsService, SmsService_HabariPay>();
builder.Services.AddScoped<IOtpNotificationService, OtpNotificationService>();
builder.Services.AddScoped<ISendOtpService, SendOtpService>();
builder.Services.AddScoped<IAccountService, AccountService>();



// -------------------------
// 3?? Configure Swagger with API key auth
// -------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "OTP API", Version = "v1" });

    c.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
    {
        Description = "API Key needed to access the endpoints. Add in header: X-API-KEY: your_key",
        In = ParameterLocation.Header,
        Name = "X-API-KEY",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "ApiKeyScheme"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "ApiKey"
                },
                Scheme = "ApiKeyScheme",
                Name = "X-API-KEY",
                In = ParameterLocation.Header
            },
            new List<string>()
        }
    });
});

var app = builder.Build();

// -------------------------
// 4?? Configure Middleware
// -------------------------

// Global exception logging
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var feature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
        if (feature?.Error != null)
        {
            Log.Error(feature.Error, "Unhandled exception");
        }

        context.Response.StatusCode = 500;
        await context.Response.WriteAsync("An unexpected error occurred.");
    });
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
//app.UseSwagger();
//app.UseSwaggerUI(c =>
//{
//    c.SwaggerEndpoint("/swagger/v1/swagger.json", "OTP API V1");
//    c.RoutePrefix = string.Empty;
//});

app.UseHttpsRedirection();

// ?? Protect API only
app.UseMiddleware<ApiKeyMiddleware>();


app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Optional: log app start
Log.Information("OTP API application started successfully");

app.Run();
