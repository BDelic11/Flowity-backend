using Flowity.Domain.Abstractions;

namespace Flowity.Domain.Bookings.Events;

public record BookingReservedDomainEvent(Guid BookingId) : IDomainEvent;