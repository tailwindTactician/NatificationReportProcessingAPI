using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using NotificationReportProcessingAPI.AutoMapper;
using NotificationReportProcessingAPI.Background;
using NotificationReportProcessingAPI.Data;
using NotificationReportProcessingAPI.Interfaces;
using NotificationReportProcessingAPI.Job;
using NotificationReportProcessingAPI.Services;
using Quartz;

var builder = WebApplication.CreateBuilder(args);

// ---------- Controllers ----------
builder.Services.AddControllers();

// ---------- Swagger ----------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Notification & Report Processing API",
        Version = "v1",
        Description = "API для управления уведомлениями и формирования отчётов"
    });
});

// ---------- PostgreSQL ----------
var connection = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connection));

// ---------- AutoMapper ----------
builder.Services.AddAutoMapper(typeof(MappingProfile));

// ---------- In-Memory Cache ----------
builder.Services.AddMemoryCache();

// ---------- Services ----------
builder.Services.AddScoped<IUserNotificationService, UserNotificationService>();
builder.Services.AddScoped<INotificationTypeService, NotificationTypeService>();
builder.Services.AddScoped<IReportLogService, ReportLogService>();

// ---------- BackgroundService ----------
builder.Services.AddHostedService<NotificationBackgroundService>();

// ---------- Quartz ----------
builder.Services.AddQuartz(q =>
{
    q.UseMicrosoftDependencyInjectionJobFactory();

    var jobKey = new JobKey("NotificationReportJob");

    q.AddJob<NotificationReportJob>(opts =>
        opts.WithIdentity(jobKey).StoreDurably());

    q.AddTrigger(opts => opts
        .WithIdentity("NotificationReportJob-trigger")
        .ForJob(jobKey)
        .WithSimpleSchedule(x => x
            .WithIntervalInMinutes(1)
            .RepeatForever()));
});

builder.Services.AddQuartzHostedService(options =>
{
    options.WaitForJobsToComplete = true;
});

// ---------- CORS ----------
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// ---------- AUTO MIGRATION (важно) ----------
try
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}
catch (Exception ex)
{
    Console.WriteLine($"Migration error: {ex.Message}");
}

// ---------- Swagger ----------
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Notification & Report API v1");
    c.RoutePrefix = "swagger";
});

app.UseHttpsRedirection();

app.UseCors("AllowFrontend");

app.MapControllers();

app.Run();
