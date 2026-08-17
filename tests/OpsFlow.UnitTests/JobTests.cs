using OpsFlow.Domain.Common;
using OpsFlow.Domain.Jobs;

namespace OpsFlow.UnitTests;

public sealed class JobTests
{
    [Fact]
    public void Job_can_follow_the_happy_path()
    {
        var now = DateTimeOffset.Parse("2026-08-17T10:00:00Z");
        var job = Job.Create(Guid.NewGuid(), Guid.NewGuid(), "Repair extraction fan", now);

        job.TransitionTo(JobStatus.Scheduled, now.AddMinutes(1));
        job.AssignTechnician(Guid.NewGuid(), now.AddMinutes(2));
        job.TransitionTo(JobStatus.InProgress, now.AddMinutes(3));
        job.RecordWork("Replaced worn belt and tested the unit.", 2.5m, now.AddMinutes(4));
        job.TransitionTo(JobStatus.Completed, now.AddMinutes(5));

        Assert.Equal(JobStatus.Completed, job.Status);
        Assert.Single(job.WorkRecords);
        Assert.Equal(4, job.StatusHistory.Count);
    }

    [Fact]
    public void Job_rejects_invalid_status_transitions()
    {
        var job = Job.Create(Guid.NewGuid(), Guid.NewGuid(), "Inspect pump", DateTimeOffset.UtcNow);

        var exception = Assert.Throws<DomainRuleViolationException>(() =>
            job.TransitionTo(JobStatus.Completed, DateTimeOffset.UtcNow));

        Assert.Contains("cannot move", exception.Message);
    }

    [Fact]
    public void Job_cannot_be_changed_after_cancellation()
    {
        var now = DateTimeOffset.UtcNow;
        var job = Job.Create(Guid.NewGuid(), Guid.NewGuid(), "Inspect valve", now);
        job.TransitionTo(JobStatus.Cancelled, now.AddMinutes(1));

        Assert.Throws<DomainRuleViolationException>(() => job.AssignTechnician(Guid.NewGuid(), now.AddMinutes(2)));
    }
}
