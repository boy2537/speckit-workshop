using System;
using Microsoft.EntityFrameworkCore;
using Serilog;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OpenTelemetry.Metrics;
using TaskBoard.Components;
using Prometheus;
using TaskBoard.Data;
using TaskBoard.Hubs;
using TaskBoard.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog early
Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Add controllers
builder.Services.AddControllers();

// Register domain services
builder.Services.AddScoped<TaskBoard.Services.ProjectService>();
builder.Services.AddScoped<TaskBoard.Services.TaskService>();
builder.Services.AddScoped<TaskBoard.Services.NotificationService>();

// Add Entity Framework Core with PostgreSQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
  ?? Environment.GetEnvironmentVariable("DATABASE_URL")
  ?? "Host=localhost;Port=5432;Database=taskboard;Username=postgres;Password=postgres";

if (connectionString.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase))
{
  var uri = new Uri(connectionString);
  var userInfo = uri.UserInfo.Split(':');
  connectionString = $"Host={uri.Host};Port={uri.Port};Database={uri.LocalPath.TrimStart('/')};Username={userInfo[0]};Password={userInfo[1]}";
}

builder.Services.AddDbContext<TaskBoardDbContext>(options =>
  options.UseNpgsql(connectionString));

// Add SignalR for real-time updates
builder.Services.AddSignalR();

// OpenTelemetry (basic tracing + metrics)
builder.Services.AddOpenTelemetry()
  .ConfigureResource(r => r.AddService("TaskBoard"))
  .WithTracing(tb => tb
    .AddAspNetCoreInstrumentation()
    .AddHttpClientInstrumentation()
    .AddEntityFrameworkCoreInstrumentation()
    .AddConsoleExporter())
  .WithMetrics(mb => mb
    .AddAspNetCoreInstrumentation()
    .AddPrometheusExporter());

var app = builder.Build();

// Apply pending migrations on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TaskBoardDbContext>();
    db.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
  app.UseExceptionHandler("/Error", createScopeForErrors: true);
  app.UseHsts();
}

// Add custom middleware for error handling and request logging
app.UseMiddleware<ErrorHandlingMiddleware>();

app.UseSerilogRequestLogging();
app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapControllers();

app.MapStaticAssets();
app.MapRazorComponents<App>()
  .AddInteractiveServerRenderMode();

// Map SignalR hubs
app.MapHub<BoardHub>("/hubs/board");

// Expose Prometheus metrics via prometheus-net (adds /metrics)
// If you prefer OpenTelemetry Prometheus exporter, replace this with
// the exporter wiring and the appropriate Map call.
app.MapMetrics();

app.Run();
