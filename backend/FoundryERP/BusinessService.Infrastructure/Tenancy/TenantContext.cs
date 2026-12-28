using BusinessService.Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace BusinessService.Infrastructure.Tenancy;

public class TenantContext : ITenantContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public TenantContext(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid TenantId
    {
        get
        {
            var tenantId = _httpContextAccessor.HttpContext?
                .User.FindFirst("TenantId")?.Value;

            if (string.IsNullOrWhiteSpace(tenantId))
            {
                throw new UnauthorizedAccessException(
                    "TenantId claim not found in JWT.");
            }

            if (!Guid.TryParse(tenantId, out var parsedTenantId))
            {
                throw new UnauthorizedAccessException(
                    "Invalid TenantId in JWT.");
            }

            return parsedTenantId;
        }
    }
}
