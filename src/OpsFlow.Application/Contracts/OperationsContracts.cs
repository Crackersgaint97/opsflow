using OpsFlow.Domain.Customers;
using OpsFlow.Domain.Jobs;

namespace OpsFlow.Application.Contracts;

public sealed record CreateCustomerRequest(string Name, string Email);
public sealed record CreateSiteRequest(string Name, string Address);
public sealed record CreateJobRequest(Guid CustomerId, Guid SiteId, string Title);
public sealed record AssignTechnicianRequest(Guid TechnicianId);
public sealed record UpdateJobStatusRequest(JobStatus Status, string? Note);
public sealed record RecordWorkRequest(string Summary, decimal Hours);

public sealed record CustomerResponse(Guid Id, string Name, string Email, IReadOnlyCollection<SiteResponse> Sites)
{
    public static CustomerResponse From(Customer customer) => new(
        customer.Id,
        customer.Name,
        customer.Email,
        customer.Sites.Select(site => new SiteResponse(site.Id, site.Name, site.Address)).ToArray());
}

public sealed record SiteResponse(Guid Id, string Name, string Address);

public sealed record JobResponse(
    Guid Id,
    Guid CustomerId,
    Guid SiteId,
    string Title,
    Guid? AssignedTechnicianId,
    JobStatus Status,
    IReadOnlyCollection<JobStatusChange> StatusHistory,
    IReadOnlyCollection<WorkRecord> WorkRecords)
{
    public static JobResponse From(Job job) => new(
        job.Id,
        job.CustomerId,
        job.SiteId,
        job.Title,
        job.AssignedTechnicianId,
        job.Status,
        job.StatusHistory,
        job.WorkRecords);
}

public sealed record PageResponse<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);
