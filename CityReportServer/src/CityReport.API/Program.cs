using CityReport.API.Bootstrap;
using CityReport.API.Extensions;
using CityReport.IoC;

var builder = WebApplication.CreateBuilder(args);

DevelopmentSecretsBootstrapper.Ensure(builder);

builder.Services.AddApiServices();
builder.Services.AddCityReportServices(builder.Configuration, builder.Environment);

var app = builder.Build();

await app.Services.InitializeInfrastructureAsync();

app.UseApiPipeline();

app.Run();

public partial class Program;
