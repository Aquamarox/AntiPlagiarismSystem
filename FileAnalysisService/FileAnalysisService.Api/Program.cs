using FileAnalysisService.Application.Interfaces;
using FileAnalysisService.Application.Services;
using FileAnalysisService.Infrastructure.Persistence;
using FileAnalysisService.Infrastructure.Storage;
using FileAnalysisService.Infrastructure.Visualization;
using Microsoft.EntityFrameworkCore;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DB
builder.Services.AddDbContext<AnalysisDbContext>(options =>
    options.UseSqlite("Data Source=/data/db/analysis.db"));

// Application
builder.Services.AddScoped<IAnalysisService, PlagiarismAnalysisService>();

// Infrastructure
builder.Services.AddScoped<IReportRepository, ReportRepository>();
builder.Services.AddScoped<IFileReader, LocalFileReader>();
builder.Services.AddHttpClient<IWordCloudGenerator, QuickChartWordCloudGenerator>();

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    _ = app.UseSwagger();
    _ = app.UseSwaggerUI();
}

app.MapControllers();

using IServiceScope scope = app.Services.CreateScope();
AnalysisDbContext db = scope.ServiceProvider.GetRequiredService<AnalysisDbContext>();
db.Database.EnsureCreated();

app.Run();