namespace Flowity.Domain.Organizations;

public record Address(
    string Country,
    string City,
    string Street,
    string PostalCode
    );