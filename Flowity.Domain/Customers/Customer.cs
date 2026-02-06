namespace Flowity.Domain.Customers;

public sealed class Customer
{

    public Guid Id { get; private set; }

    public Guid OrganizationId { get; private set; }

    public string PhoneE164 { get; private set; }

    public string? DisplayName { get; private set; }

    public string? Email { get; private set; }

    public bool IsBlocked { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

} 