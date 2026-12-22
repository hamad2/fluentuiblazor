using CCFluentBlazor.Api.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace CCFluentBlazor.Api.Extensions
{
    public sealed class AuthorizationOperationalFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            bool allowsAnonymous = context.ApiDescription.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any() ||
                                   HasAttribute<AllowAnonymousAttribute>(context);

            if (allowsAnonymous)
            {
                operation.Security = [];
                return;
            }

            // The fallback policy secures even endpoints without an explicit [Authorize].
            operation.Security =
            [
                new OpenApiSecurityRequirement
                {
                    [
                        new OpenApiSecuritySchemeReference(ApiAuthenticationHeaders.ApiKey, context.Document)
                    ] = []
                }
            ];

            operation.Parameters ??= [];

            if (!operation.Parameters.Any(parameter =>
                    parameter.In == ParameterLocation.Header &&
                    string.Equals(parameter.Name, ApiAuthenticationHeaders.UserId, StringComparison.OrdinalIgnoreCase)))
            {
                operation.Parameters.Add(new OpenApiParameter
                {
                    Name = ApiAuthenticationHeaders.UserId,
                    In = ParameterLocation.Header,
                    Required = false,
                    Description = "Optional employee account identifier.",
                    Schema = new OpenApiSchema { Type = JsonSchemaType.String }
                });
            }

            if (string.IsNullOrWhiteSpace(operation.Summary))
            {
                operation.Summary = "Requires Authorization";
            }
            else if (!operation.Summary.Contains("Requires Authorization", StringComparison.OrdinalIgnoreCase))
            {
                operation.Summary += " (🔒 Requires Authorization)";
            }
        }

        private static bool HasAttribute<TAttribute>(OperationFilterContext context)
            where TAttribute : Attribute
        {
            return context.MethodInfo.GetCustomAttributes(typeof(TAttribute), inherit: true).Any() ||
                   context.MethodInfo.DeclaringType?.GetCustomAttributes(typeof(TAttribute), inherit: true).Any() == true;
        }
    }
}
