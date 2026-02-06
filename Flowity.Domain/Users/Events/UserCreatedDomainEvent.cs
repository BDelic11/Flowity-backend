using Flowity.Domain.Abstractions;

namespace Flowity.Domain.Users.Events;

public sealed record UserCreatedDomainEvent(Guid UserId)  : IDomainEvent;