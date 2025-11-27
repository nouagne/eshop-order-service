using OrderService.API.MiddleWares;
using OrderService.Application;
using OrderService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddHealthChecks();

var app = builder.Build();

// Log l'environnement pour être sûr
var cs = builder.Configuration.GetConnectionString("Default") ?? "(null)";
app.Logger.LogInformation("ASPNETCORE_ENVIRONMENT = {env}", app.Environment.EnvironmentName);

app.UseMiddleware<GlobalErrorHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(o => { o.SwaggerEndpoint("/openapi/v1.json", "OrderService v1"); o.RoutePrefix = "openapi"; });
}

app.MapHealthChecks("/health");
app.UseAuthorization();

app.MapControllers();
app.MapGet("/", () => Results.Redirect("/openapi"));

app.Run();

public partial class Program { }