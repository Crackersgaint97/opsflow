using System.Collections.Concurrent;
using OpsFlow.Application.Abstractions;
using OpsFlow.Domain.Customers;
using OpsFlow.Domain.Jobs;

namespace OpsFlow.Infrastructure.Stores;

public sealed class InMemoryOpsFlowStore : IOpsFlowStore
{
    private readonly ConcurrentDictionary<Guid, Customer> _customers = new();
    private readonly ConcurrentDictionary<Guid, Job> _jobs = new();

    public Task AddCustomerAsync(Customer customer, CancellationToken cancellationToken)
    {
        _customers[customer.Id] = customer;
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<Customer>> ListCustomersAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<Customer> customers = _customers.Values.ToArray();
        return Task.FromResult(customers);
    }

    public Task<Customer?> GetCustomerAsync(Guid customerId, CancellationToken cancellationToken)
    {
        _customers.TryGetValue(customerId, out var customer);
        return Task.FromResult(customer);
    }

    public Task AddJobAsync(Job job, CancellationToken cancellationToken)
    {
        _jobs[job.Id] = job;
        return Task.CompletedTask;
    }

    public Task<Job?> GetJobAsync(Guid jobId, CancellationToken cancellationToken)
    {
        _jobs.TryGetValue(jobId, out var job);
        return Task.FromResult(job);
    }
}
