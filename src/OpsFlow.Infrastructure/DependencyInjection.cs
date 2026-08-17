using Microsoft.Extensions.DependencyInjection;
using OpsFlow.Application.Abstractions;
using OpsFlow.Infrastructure.Clock;
using OpsFlow.Infrastructure.Stores;

namespace OpsFlow.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IOpsFlowStore, InMemoryOpsFlowStore>();
        services.AddSingleton<IClock, SystemClock>();
        return services;
    }
}
