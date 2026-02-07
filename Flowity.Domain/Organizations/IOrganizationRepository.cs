namespace Flowity.Domain.Organizations;

public interface IOrganizationRepository
{
    Task<Organization> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task Add(Organization organization);
}