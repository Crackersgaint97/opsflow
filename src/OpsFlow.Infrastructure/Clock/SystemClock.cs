using OpsFlow.Application.Abstractions;

namespace OpsFlow.Infrastructure.Clock;

public sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
