using FileStoringService.Application.Interfaces;
using FileStoringService.Application.Services;
using FileStoringService.Infrastructure.Analysis;
using FileStoringService.Infrastructure.Persistence;
using FileStoringService.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext
builder.Services.AddDbContext<WorkDbContext>(options =>
    options.UseSqlite("Data Source=/data/db/filestoring.db"));

// Application
builder.Services.AddScoped<IFileService, FileService>();

// Infrastructure
builder.Services.AddScoped<IWorkRepository, WorkRepository>();
builder.Services.AddScoped<IFileStorage, FileSystemStorage>();
builder.Services.AddSingleton<AnalysisBackgroundQueue>();
builder.Services.AddScoped<IAnalysisQueue, HttpAnalysisNotifier>();
builder.Services.AddHostedService<AnalysisWorker>();

// HttpClient
builder.Services.AddHttpClient("AnalysisService", client =>
{
    string baseUrl = builder.Configuration["AnalysisService:BaseUrl"] ?? "http://file-analysis-service";
    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(15);
});

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    _ = app.UseSwagger();
    _ = app.UseSwaggerUI();
}

app.MapControllers();

using IServiceScope scope = app.Services.CreateScope();
WorkDbContext db = scope.ServiceProvider.GetRequiredService<WorkDbContext>();
db.Database.EnsureCreated();

app.Run();