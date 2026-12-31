namespace FoundryERP.Contracts.Events;

public record TenantRegisteredEvent(
    Guid TenantId,
    string CompanyName,
    string CompanyEmail,
    DateTime RegisteredAt
);