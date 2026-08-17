namespace OpsFlow.Application.Abstractions;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
