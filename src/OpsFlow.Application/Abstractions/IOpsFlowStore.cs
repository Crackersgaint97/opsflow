using OpsFlow.Domain.Customers;
using OpsFlow.Domain.Jobs;

namespace OpsFlow.Application.Abstractions;

public interface IOpsFlowStore
{
    Task AddCustomerAsync(Customer customer, CancellationToken cancellationToken);
    Task<IReadOnlyList<Customer>> ListCustomersAsync(CancellationToken cancellationToken);
    Task<Customer?> GetCustomerAsync(Guid customerId, CancellationToken cancellationToken);
    Task AddJobAsync(Job job, CancellationToken cancellationToken);
    Task<Job?> GetJobAsync(Guid jobId, CancellationToken cancellationToken);
}
