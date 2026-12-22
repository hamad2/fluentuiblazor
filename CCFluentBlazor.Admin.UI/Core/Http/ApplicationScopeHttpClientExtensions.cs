using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Http;
using Microsoft.Extensions.Options;

namespace CCFluentBlazor.Admin.UI.Core.Http
{
    public static class ApplicationScopeHttpClientExtensions
    {
        // Keep the application handler in the caller/circuit scope, not the HttpClientFactory handler scope.
        // Resolve the keyed HttpClient rather than using IHttpClientFactory.CreateClient for this client.
        public static IHttpClientBuilder AddApplicationScopeHandler<THandler>(
            this IHttpClientBuilder builder)
            where THandler : DelegatingHandler
        {
            ArgumentNullException.ThrowIfNull(builder);

            var clientName = builder.Name;

            builder.Services.TryAddTransient<THandler>();

            builder.Services.AddKeyedScoped<HttpClient>(
                clientName,
                (serviceProvider, _) =>
                {
                    var applicationScopeHandler =
                        serviceProvider.GetRequiredService<THandler>();

                    applicationScopeHandler.InnerHandler =
                        serviceProvider
                            .GetRequiredService<IHttpMessageHandlerFactory>()
                            .CreateHandler(clientName);

                    var client = new HttpClient(
                        applicationScopeHandler,
                        disposeHandler: false);

                    var options = serviceProvider
                        .GetRequiredService<
                            IOptionsMonitor<HttpClientFactoryOptions>>()
                        .Get(clientName);

                    foreach (var configureClient in options.HttpClientActions)
                    {
                        configureClient(client);
                    }

                    return client;
                });

            return builder;
        }
    }
}
