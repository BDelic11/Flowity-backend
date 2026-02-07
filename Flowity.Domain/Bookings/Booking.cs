using Flowity.Domain.Abstractions;
using Flowity.Domain.Bookings.Events;

namespace Flowity.Domain.Bookings;

public sealed class Booking : Entity
{
    
    private Booking(
        Guid id,
        Guid organizationId,
        Guid customerId,
        Guid serviceCatalogItemId,
        DateTimeOffset startAt,
        DateTimeOffset endAt,
        BookingSource source,
        Guid? workerId
        ) : base(id)
    {
        OrganizationId = organizationId;
        CustomerId = customerId;
        ServiceCatalogItemId = serviceCatalogItemId;
        WorkerId = workerId;

        StartAt = startAt;
        EndAt = endAt;

        Status = BookingStatus.PendingConfirmation;
        Source = source;

        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = CreatedAt;
    }
    
    public Guid OrganizationId { get; private set; }
    public Guid CustomerId { get; private set; }
    public Guid? WorkerId { get; private set; }
    public Guid ServiceCatalogItemId { get; private set; }

    public DateTimeOffset StartAt { get; private set; }
    public DateTimeOffset EndAt { get; private set; }

    public BookingStatus Status { get; private set; }
    public BookingSource Source { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    
    // create factory method
    public static Booking Reserve(
        Guid organizationId,
        Guid customerId, 
        Guid serviceCatalogItemId, 
        DateTimeOffset startAt, 
        DateTimeOffset endAt,
        BookingSource source,
        Guid workerId
        )
    {
        var booking = new Booking(
            Guid.NewGuid(),
            organizationId,
            customerId,
            serviceCatalogItemId,
            startAt,
            endAt,
            source,
            workerId
        );
            
        booking.RaiseDomainEvent(new BookingReservedDomainEvent(booking.Id));
        
        return booking;
    }
}