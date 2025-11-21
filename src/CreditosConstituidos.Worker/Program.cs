using CreditosConstituidos.Infrastructure.DependencyInjection;
using CreditosConstituidos.Worker.Workers;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHostedService<CreditoIntegrationWorker>();

var host = builder.Build();
host.Run();
