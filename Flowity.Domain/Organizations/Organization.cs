using Flowity.Domain.Abstractions;
using Flowity.Domain.Common.ValueObjects;

namespace Flowity.Domain.Organizations;

public sealed class Organization : Entity
{
    public Organization(
        Guid id,
        Name name,
        Description? description,
        Slug slug, 
        Phone phone,
        Email? email, 
        Address address,
        bool isActive,
        DateTimeOffset createdAt, 
        DateTimeOffset updatedAt)
        : base(id)
    {
        Name = name;
        Description = description;
        Slug = slug;
        Phone = phone;
        Email = email;
        Address = address;
        IsActive = isActive;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public Organization(Guid id) : base(id)
    {
        
    }

    public Name Name { get; private set; }
    public Description? Description { get; private set; }
    
    public Slug Slug { get; private set; }
    public Phone Phone { get; private set; }
    public Email? Email { get; private set; }
    public Address Address { get; private set; }
    
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    
}