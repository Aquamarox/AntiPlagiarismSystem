using ApiGateway.Infrastructure.Services;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Настройка HttpClient
builder.Services.AddHttpClient("FileStoring", client =>
    client.BaseAddress = new Uri(builder.Configuration["Services:FileStoring"]!));
builder.Services.AddHttpClient("FileAnalysis", client =>
    client.BaseAddress = new Uri(builder.Configuration["Services:FileAnalysis"]!));

// Сервисы шлюза
builder.Services.AddScoped<IFileStoringGatewayService, FileStoringGatewayService>();
builder.Services.AddScoped<IFileAnalysisGatewayService, FileAnalysisGatewayService>();

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    _ = app.UseSwagger();
    _ = app.UseSwaggerUI();
}

_ = app.MapControllers();

app.Run();