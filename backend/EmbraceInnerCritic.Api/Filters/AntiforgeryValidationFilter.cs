using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace EmbraceInnerCritic.Api.Filters;

public sealed class AntiforgeryValidationFilter(IAntiforgery antiforgery)
    : IAsyncAuthorizationFilter
{
    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var method = context.HttpContext.Request.Method;
        var endpoint = context.ActionDescriptor.RouteValues;
        if (endpoint.TryGetValue("controller", out var controller)
            && endpoint.TryGetValue("action", out var action)
            && controller == "StrengthPurchase" && action is "Notify" or "Return")
            return;
        if (HttpMethods.IsGet(method)
            || HttpMethods.IsHead(method)
            || HttpMethods.IsOptions(method)
            || HttpMethods.IsTrace(method))
        {
            return;
        }

        try
        {
            await antiforgery.ValidateRequestAsync(context.HttpContext);
        }
        catch (AntiforgeryValidationException)
        {
            context.Result = new BadRequestObjectResult(new
            {
                error = "CSRF token 無效或遺失。"
            });
        }
    }
}
