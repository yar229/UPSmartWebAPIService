using Serilog;
using UpsInfoService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext());

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<SqliteDbLocator>();
builder.Services.AddSingleton<UpsInfoDataService>();
builder.Services.AddSingleton<UpsInfoCache>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

await app.Services.GetRequiredService<UpsInfoCache>().RefreshAsync();

app.Run();