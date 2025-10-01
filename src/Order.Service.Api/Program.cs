using Order.Service.Api;
using Order.Service.Api.Endpoints;
using Order.Service.Application;
using Order.Service.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApiServices()
    .AddApplicationServices()
    .AddInfrastructureServices();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapHealthChecks("/health");
app.MapProductEndpoints();
app.MapOrderEndpoints();
app.MapReportEndpoints();

app.UseHttpsRedirection();
app.UseExceptionHandler();

app.Run();
