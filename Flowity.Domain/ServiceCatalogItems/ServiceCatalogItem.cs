using Flowity.Domain.Abstractions;
using Flowity.Domain.Common;

namespace Flowity.Domain.ServiceCatalogItems;

public sealed class ServiceCatalogItem : Entity
{
    public ServiceCatalogItem(
        Guid id,
        Guid organizationId,
        string name,
        TimeRange durationMin,
        DateTimeOffset createdAt,
        DateTimeOffset updatedAt,
        int bufferBeforeMin = 0,
        int bufferAfterMin = 0,
        string? description = null,
        decimal? priceMin = null,
        decimal? priceMax = null
        ) : base(id)
    {
        OrganizationId = organizationId;
        Name = name;
        Description = description;

        DurationMin = durationMin;
        BufferBeforeMin = bufferBeforeMin;
        BufferAfterMin = bufferAfterMin;

        PriceMin = priceMin;
        PriceMax = priceMax;

        IsActive = true;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
        
        LastBooked = updatedAt;

    }
    public Guid OrganizationId { get; private set; }

    public string Name { get; private set; }
    public string? Description { get; private set; }

    public TimeRange DurationMin { get; private set; }
    public int BufferBeforeMin { get; private set; }
    public int BufferAfterMin { get; private set; }

    public decimal? PriceMin { get; private set; }
    public decimal? PriceMax { get; private set; }

    public bool IsActive { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    
    public DateTimeOffset? LastBooked { get; internal set; }
}