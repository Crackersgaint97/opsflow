using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Mvc;
using OpsFlow.Api;
using OpsFlow.Application.Contracts;
using OpsFlow.Application.Services;
using OpsFlow.Domain.Jobs;
using OpsFlow.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddHealthChecks()
    .AddCheck("process", () => Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy(), ["live"])
    .AddCheck("application", () => Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy(), ["ready"]);
builder.Services.AddOpenApi();
builder.Services.AddInfrastructure();
builder.Services.AddScoped<OperationsService>();

var app = builder.Build();

app.UseExceptionHandler();

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = registration => registration.Tags.Contains("live")
});
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = registration => registration.Tags.Contains("ready")
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

var api = app.MapGroup("/api/v1");

api.MapPost("/customers", async (CreateCustomerRequest request, OperationsService service, CancellationToken cancellationToken) =>
{
    var customer = await service.CreateCustomerAsync(request, cancellationToken);
    return Results.Created($"/api/v1/customers/{customer.Id}", customer);
})
.WithName("CreateCustomer")
.WithTags("Customers");

api.MapGet("/customers", async (int? page, int? pageSize, OperationsService service, CancellationToken cancellationToken) =>
    Results.Ok(await service.ListCustomersAsync(page ?? 1, pageSize ?? 25, cancellationToken)))
    .WithName("ListCustomers")
    .WithTags("Customers");

api.MapPost("/customers/{customerId:guid}/sites", async (Guid customerId, CreateSiteRequest request, OperationsService service, CancellationToken cancellationToken) =>
{
    var customer = await service.AddSiteAsync(customerId, request, cancellationToken);
    return customer is null ? Results.NotFound() : Results.Ok(customer);
})
.WithName("CreateSite")
.WithTags("Customers");

api.MapPost("/jobs", async (CreateJobRequest request, OperationsService service, CancellationToken cancellationToken) =>
{
    var job = await service.CreateJobAsync(request, cancellationToken);
    return job is null ? Results.NotFound() : Results.Created($"/api/v1/jobs/{job.Id}", job);
})
.WithName("CreateJob")
.WithTags("Jobs");

api.MapGet("/jobs/{jobId:guid}", async (Guid jobId, OperationsService service, CancellationToken cancellationToken) =>
{
    var job = await service.GetJobAsync(jobId, cancellationToken);
    return job is null ? Results.NotFound() : Results.Ok(job);
})
.WithName("GetJob")
.WithTags("Jobs");

api.MapPost("/jobs/{jobId:guid}/technician", async (Guid jobId, AssignTechnicianRequest request, OperationsService service, CancellationToken cancellationToken) =>
{
    var job = await service.AssignTechnicianAsync(jobId, request, cancellationToken);
    return job is null ? Results.NotFound() : Results.Ok(job);
})
.WithName("AssignTechnician")
.WithTags("Jobs");

api.MapPost("/jobs/{jobId:guid}/status", async (Guid jobId, UpdateJobStatusRequest request, OperationsService service, CancellationToken cancellationToken) =>
{
    var job = await service.UpdateJobStatusAsync(jobId, request, cancellationToken);
    return job is null ? Results.NotFound() : Results.Ok(job);
})
.WithName("UpdateJobStatus")
.WithTags("Jobs");

api.MapPost("/jobs/{jobId:guid}/work", async (Guid jobId, RecordWorkRequest request, OperationsService service, CancellationToken cancellationToken) =>
{
    var job = await service.RecordWorkAsync(jobId, request, cancellationToken);
    return job is null ? Results.NotFound() : Results.Ok(job);
})
.WithName("RecordWork")
.WithTags("Jobs");

app.Run();

public partial class Program;
