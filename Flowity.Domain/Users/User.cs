namespace Flowity.Domain.Users;

public sealed class User
{
    public User(
        Guid id,
        Guid organizationId,
        UserRole role,
        string firstName, 
        string lastName, 
        string email,
        string passwordHash, 
        string? phone,
        bool isActive, 
        DateTimeOffset createdAt,
        DateTimeOffset updatedAt)
    {
        Id = id;
        OrganizationId = organizationId;
        Role = role;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PasswordHash = passwordHash;
        Phone = phone;
        IsActive = isActive;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public Guid Id { get; private set; }

    public Guid OrganizationId { get; private set; }

    public UserRole Role { get; private set; }

    public string FirstName { get; private set; }
    public string LastName { get; private set; }

    public string Email { get; private set; }
    public string PasswordHash { get; private set; }

    public string? Phone { get; private set; }

    public bool IsActive { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
}