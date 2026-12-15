using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AudioPool.WebApi.Attributes;

// our attributes Can be placed on a controller class or an individual action
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class ApiTokenAttribute : Attribute, IAuthorizationFilter {
    private static readonly string ExpectedToken =
    Environment.GetEnvironmentVariable("AUDIOPOOL_API_TOKEN")
    ?? throw new InvalidOperationException("API token is missing.");

    public void OnAuthorization(AuthorizationFilterContext context) {
        // Require exactly one api-token header value matching our token
        var headers = context.HttpContext.Request.Headers;

        if (!headers.TryGetValue("api-token", out var token) // if api-token header is missing
            || token.Count != 1 // or there isnt excatly one token
            || token[0] != ExpectedToken)
        {
            //stop the request before the controller action runs.
            context.Result = new UnauthorizedResult();
        }
    }
}