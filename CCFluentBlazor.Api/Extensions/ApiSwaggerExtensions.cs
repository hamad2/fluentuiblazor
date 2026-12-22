using CCFluentBlazor.Api.Authentication;
using Microsoft.OpenApi;

namespace CCFluentBlazor.Api.Extensions
{
    public static class ApiSwaggerExtensions
    {
        public static void AddApiSwagger(this WebApplicationBuilder builder)
        {
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "CCFluentBlazor.Api",
                    Version = "v1"
                });
                options.OperationFilter<AuthorizationOperationalFilter>();
                options.AddSecurityDefinition(ApiAuthenticationHeaders.ApiKey, new OpenApiSecurityScheme
                {
                    Name = ApiAuthenticationHeaders.ApiKey,
                    Type = SecuritySchemeType.ApiKey,
                    In = ParameterLocation.Header,
                    Description = "Enter the application API access key."
                });
            });
        }

        public static void UseApiSwagger(this WebApplication app)
        {
            if (app.Environment.IsDevelopment() ||
                app.Environment.IsEnvironment("Local") ||
                app.Configuration.GetValue<bool>("ShowSwagger"))
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
        }
    }
}
