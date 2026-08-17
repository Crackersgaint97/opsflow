using OpsFlow.Domain.Common;

namespace OpsFlow.Domain.Customers;

public sealed class Customer
{
    private readonly List<ServiceSite> _sites = [];

    private Customer()
    {
    }

    private Customer(Guid id, string name, string email, DateTimeOffset createdAt)
    {
        Id = id;
        Name = name;
        Email = email;
        CreatedAt = createdAt;
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }
    public IReadOnlyCollection<ServiceSite> Sites => _sites;

    public static Customer Create(string name, string email, DateTimeOffset createdAt)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainRuleViolationException("Customer name is required.");
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new DomainRuleViolationException("Customer email is required.");
        }

        return new Customer(Guid.NewGuid(), name.Trim(), email.Trim(), createdAt);
    }

    public ServiceSite AddSite(string name, string address)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(address))
        {
            throw new DomainRuleViolationException("A site name and address are required.");
        }

        var site = new ServiceSite(Guid.NewGuid(), Id, name.Trim(), address.Trim());
        _sites.Add(site);
        return site;
    }
}

public sealed record ServiceSite(Guid Id, Guid CustomerId, string Name, string Address);
