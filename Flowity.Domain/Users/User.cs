using Flowity.Domain.Abstractions;
using Flowity.Domain.Common.ValueObjects;
using Flowity.Domain.Users.Events;

namespace Flowity.Domain.Users;

public sealed class User : Entity
{
    public User(
        Guid id,
        Guid organizationId,
        UserRole role,
        FirstName firstName, 
        LastName lastName, 
        Email email,
        Hash passwordHash, 
        Phone? phone,
        bool isActive, 
        DateTimeOffset createdAt,
        DateTimeOffset updatedAt) : base(id)
    {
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
    public Guid OrganizationId { get; private set; }
    public UserRole Role { get; private set; }

    public FirstName FirstName { get; private set; }
    public LastName LastName { get; private set; }

    public Email Email { get; private set; }
    public Hash PasswordHash { get; private set; }

    public Phone? Phone { get; private set; }

    public bool IsActive { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    
    // Factory for creating user
    public static User Create(
        Guid organizationId,
        UserRole role,
        FirstName firstName,
        LastName lastName, 
        Email email, 
        Hash passwordHash, 
        Phone phone, 
        bool isActive,
        DateTimeOffset createdAt,
        DateTimeOffset updatedAt)
        
    {
        var user = new User(
            Guid.NewGuid(), 
            organizationId,
            role,
            firstName,
            lastName,
            email,
            passwordHash,
            phone,
            isActive,
            createdAt,
            updatedAt
            );
        
        // publish event
        user.RaiseDomainEvent(new UserCreatedDomainEvent(user.Id));
    
        return user;
    }
}