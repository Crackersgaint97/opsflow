using OpsFlow.Domain.Common;

namespace OpsFlow.Domain.Jobs;

public enum JobStatus
{
    Draft,
    Scheduled,
    InProgress,
    Completed,
    Cancelled
}

public sealed class Job
{
    private readonly List<JobStatusChange> _statusHistory = [];
    private readonly List<WorkRecord> _workRecords = [];

    private Job()
    {
    }

    private Job(Guid id, Guid customerId, Guid siteId, string title, DateTimeOffset createdAt)
    {
        Id = id;
        CustomerId = customerId;
        SiteId = siteId;
        Title = title;
        CreatedAt = createdAt;
        Status = JobStatus.Draft;
        _statusHistory.Add(new JobStatusChange(JobStatus.Draft, createdAt, "Job created."));
    }

    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public Guid SiteId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public Guid? AssignedTechnicianId { get; private set; }
    public JobStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public IReadOnlyCollection<JobStatusChange> StatusHistory => _statusHistory;
    public IReadOnlyCollection<WorkRecord> WorkRecords => _workRecords;

    public static Job Create(Guid customerId, Guid siteId, string title, DateTimeOffset createdAt)
    {
        if (customerId == Guid.Empty || siteId == Guid.Empty)
        {
            throw new DomainRuleViolationException("A customer and site are required for a job.");
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainRuleViolationException("Job title is required.");
        }

        return new Job(Guid.NewGuid(), customerId, siteId, title.Trim(), createdAt);
    }

    public void AssignTechnician(Guid technicianId, DateTimeOffset changedAt)
    {
        EnsureEditable();

        if (technicianId == Guid.Empty)
        {
            throw new DomainRuleViolationException("A valid technician is required.");
        }

        AssignedTechnicianId = technicianId;
    }

    public void TransitionTo(JobStatus nextStatus, DateTimeOffset changedAt, string? note = null)
    {
        if (nextStatus == Status)
        {
            throw new DomainRuleViolationException("The job is already in that status.");
        }

        if (!IsAllowedTransition(Status, nextStatus))
        {
            throw new DomainRuleViolationException($"A job cannot move from {Status} to {nextStatus}.");
        }

        Status = nextStatus;
        _statusHistory.Add(new JobStatusChange(nextStatus, changedAt, note));
    }

    public void RecordWork(string summary, decimal hours, DateTimeOffset recordedAt)
    {
        if (Status is not (JobStatus.InProgress or JobStatus.Completed))
        {
            throw new DomainRuleViolationException("Work can only be recorded for an active or completed job.");
        }

        if (string.IsNullOrWhiteSpace(summary) || hours <= 0)
        {
            throw new DomainRuleViolationException("A work summary and a positive number of hours are required.");
        }

        _workRecords.Add(new WorkRecord(Guid.NewGuid(), summary.Trim(), hours, recordedAt));
    }

    private void EnsureEditable()
    {
        if (Status is JobStatus.Completed or JobStatus.Cancelled)
        {
            throw new DomainRuleViolationException("A completed or cancelled job cannot be changed.");
        }
    }

    private static bool IsAllowedTransition(JobStatus current, JobStatus next) => (current, next) switch
    {
        (JobStatus.Draft, JobStatus.Scheduled) => true,
        (JobStatus.Draft, JobStatus.Cancelled) => true,
        (JobStatus.Scheduled, JobStatus.InProgress) => true,
        (JobStatus.Scheduled, JobStatus.Cancelled) => true,
        (JobStatus.InProgress, JobStatus.Completed) => true,
        (JobStatus.InProgress, JobStatus.Cancelled) => true,
        _ => false
    };
}

public sealed record JobStatusChange(JobStatus Status, DateTimeOffset ChangedAt, string? Note);
public sealed record WorkRecord(Guid Id, string Summary, decimal Hours, DateTimeOffset RecordedAt);
