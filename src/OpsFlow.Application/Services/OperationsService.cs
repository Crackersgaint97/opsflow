using OpsFlow.Application.Abstractions;
using OpsFlow.Application.Contracts;
using OpsFlow.Domain.Customers;
using OpsFlow.Domain.Jobs;

namespace OpsFlow.Application.Services;

public sealed class OperationsService(IOpsFlowStore store, IClock clock)
{
    public async Task<CustomerResponse> CreateCustomerAsync(CreateCustomerRequest request, CancellationToken cancellationToken)
    {
        var customer = Customer.Create(request.Name, request.Email, clock.UtcNow);
        await store.AddCustomerAsync(customer, cancellationToken);
        return CustomerResponse.From(customer);
    }

    public async Task<CustomerResponse?> AddSiteAsync(Guid customerId, CreateSiteRequest request, CancellationToken cancellationToken)
    {
        var customer = await store.GetCustomerAsync(customerId, cancellationToken);
        if (customer is null)
        {
            return null;
        }

        customer.AddSite(request.Name, request.Address);
        return CustomerResponse.From(customer);
    }

    public async Task<PageResponse<CustomerResponse>> ListCustomersAsync(int page, int pageSize, CancellationToken cancellationToken)
    {
        var customers = await store.ListCustomersAsync(cancellationToken);
        var safePage = Math.Max(page, 1);
        var safePageSize = Math.Clamp(pageSize, 1, 100);
        var items = customers
            .OrderBy(customer => customer.Name)
            .Skip((safePage - 1) * safePageSize)
            .Take(safePageSize)
            .Select(CustomerResponse.From)
            .ToArray();

        return new PageResponse<CustomerResponse>(items, safePage, safePageSize, customers.Count);
    }

    public async Task<JobResponse?> CreateJobAsync(CreateJobRequest request, CancellationToken cancellationToken)
    {
        var customer = await store.GetCustomerAsync(request.CustomerId, cancellationToken);
        if (customer is null || customer.Sites.All(site => site.Id != request.SiteId))
        {
            return null;
        }

        var job = Job.Create(request.CustomerId, request.SiteId, request.Title, clock.UtcNow);
        await store.AddJobAsync(job, cancellationToken);
        return JobResponse.From(job);
    }

    public async Task<JobResponse?> GetJobAsync(Guid jobId, CancellationToken cancellationToken)
    {
        var job = await store.GetJobAsync(jobId, cancellationToken);
        return job is null ? null : JobResponse.From(job);
    }

    public async Task<JobResponse?> AssignTechnicianAsync(Guid jobId, AssignTechnicianRequest request, CancellationToken cancellationToken)
    {
        var job = await store.GetJobAsync(jobId, cancellationToken);
        if (job is null)
        {
            return null;
        }

        job.AssignTechnician(request.TechnicianId, clock.UtcNow);
        return JobResponse.From(job);
    }

    public async Task<JobResponse?> UpdateJobStatusAsync(Guid jobId, UpdateJobStatusRequest request, CancellationToken cancellationToken)
    {
        var job = await store.GetJobAsync(jobId, cancellationToken);
        if (job is null)
        {
            return null;
        }

        job.TransitionTo(request.Status, clock.UtcNow, request.Note);
        return JobResponse.From(job);
    }

    public async Task<JobResponse?> RecordWorkAsync(Guid jobId, RecordWorkRequest request, CancellationToken cancellationToken)
    {
        var job = await store.GetJobAsync(jobId, cancellationToken);
        if (job is null)
        {
            return null;
        }

        job.RecordWork(request.Summary, request.Hours, clock.UtcNow);
        return JobResponse.From(job);
    }
}
