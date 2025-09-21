using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace M02.ResourceFilters.Filter;

public class TenantValidationFilter(IConfiguration _configuration) : IAsyncResourceFilter
{
    public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
    {
        var tenantId = context.HttpContext.Request.Headers["tenantId"].ToString();
        var apiKey = context.HttpContext.Request.Headers["x-api-key"].ToString();

        var expectedKey = _configuration[$"Tenants:{tenantId}:ApiKey"];

        if (string.IsNullOrEmpty(expectedKey) || expectedKey != apiKey)
        {
            context.Result = new UnauthorizedResult();
            return;
        }
        await next();
    }
}