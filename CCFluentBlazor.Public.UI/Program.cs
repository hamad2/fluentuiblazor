using CCFluentBlazor.Public.UI.Components;
using CCFluentBlazor.Public.UI.Extensions;
using CCSecretsManager.Library.Keeper;
using CollinCounty.Serilog;
using Microsoft.FluentUI.AspNetCore.Components;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// ### Configuration and secrets
builder.AddApplicationConfiguration();
builder.Configuration.AddKeeperSecrets(builder.Configuration);
builder.Configuration.AddEnvironmentVariables();

// ### Logging
builder.AddCCLogging(builder.Configuration);

if (builder.Environment.IsEnvironment("Local"))
{
    builder.WebHost.UseStaticWebAssets();
}

// ### Application infrastructure
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddFluentUIComponents();
builder.AddApiClient();
builder.AddCCSystemStatus();
builder.Services.AddAttributedServices();

var app = builder.Build();

// ### IIS application path (IIS may already supply PathBase)
var pathBase = app.Configuration["UIPathBase"]?.TrimEnd('/');
if (!string.IsNullOrEmpty(pathBase))
{
    if (!pathBase.StartsWith('/') || pathBase.StartsWith("//") || pathBase.Contains('?') || pathBase.Contains('#'))
        throw new InvalidOperationException("UIPathBase must be an application-relative path beginning with a single slash.");
    app.UsePathBase(pathBase);
}

if (!app.Environment.IsDevelopment() && !app.Environment.IsEnvironment("Local"))
{
    app.UseExceptionHandler("/error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapCCSystemStatusEndpoint();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

try
{
    app.Run();
}
catch (Exception exception)
{
    Log.Fatal(exception, "Application terminated unexpectedly.");
    throw;
}
finally
{
    Log.CloseAndFlush();
}
