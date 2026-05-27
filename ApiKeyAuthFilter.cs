using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TechTallerTest
{
    public class ApiKeyAuthFilter : IAuthorizationFilter
    {
        private readonly ApiKeyValidation _apiKeyValidation;

        public ApiKeyAuthFilter(ApiKeyValidation apiKeyValidation)
        {
            _apiKeyValidation = apiKeyValidation;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            if (!context.HttpContext.Request.Headers.TryGetValue(ApiKeyValidation.Constants.ApiKeyHeaderName, out var extractedApiKey))
            {
                context.Result = new ContentResult
                {
                    StatusCode = 401,
                    Content = "Api Key was not provided."
                };
                return;
            }

            if (!_apiKeyValidation.IsValidApiKey(extractedApiKey!))
            {
                context.Result = new ContentResult
                {
                    StatusCode = 403,
                    Content = "Unauthorized client."
                };
            }
        }
    }
}
