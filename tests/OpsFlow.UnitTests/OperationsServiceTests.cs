using OpsFlow.Application.Abstractions;
using OpsFlow.Application.Contracts;
using OpsFlow.Application.Services;
using OpsFlow.Domain.Customers;
using OpsFlow.Domain.Jobs;

namespace OpsFlow.UnitTests;

public sealed class OperationsServiceTests
{
    [Fact]
    public async Task Create_job_requires_a_site_belonging_to_the_customer()
    {
        var store = new FakeStore();
        var customer = Customer.Create("Acme Services", "ops@acme.example", DateTimeOffset.UtcNow);
        await store.AddCustomerAsync(customer, CancellationToken.None);
        var service = new OperationsService(store, new FixedClock());

        var result = await service.CreateJobAsync(
            new CreateJobRequest(customer.Id, Guid.NewGuid(), "Replace filter"),
            CancellationToken.None);

        Assert.Null(result);
    }

    private sealed class FixedClock : IClock
    {
        public DateTimeOffset UtcNow => DateTimeOffset.Parse("2026-08-17T10:00:00Z");
    }

    private sealed class FakeStore : IOpsFlowStore
    {
        private readonly Dictionary<Guid, Customer> customers = [];
        private readonly Dictionary<Guid, Job> jobs = [];

        public Task AddCustomerAsync(Customer customer, CancellationToken cancellationToken)
        {
            customers[customer.Id] = customer;
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<Customer>> ListCustomersAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<Customer>>(customers.Values.ToArray());

        public Task<Customer?> GetCustomerAsync(Guid customerId, CancellationToken cancellationToken) =>
            Task.FromResult(customers.GetValueOrDefault(customerId));

        public Task AddJobAsync(Job job, CancellationToken cancellationToken)
        {
            jobs[job.Id] = job;
            return Task.CompletedTask;
        }

        public Task<Job?> GetJobAsync(Guid jobId, CancellationToken cancellationToken) =>
            Task.FromResult(jobs.GetValueOrDefault(jobId));
    }
}
