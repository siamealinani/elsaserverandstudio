using System.Text.Json;
using Elsa.Studio.Contracts;
using Elsa.Studio.Core.BlazorWasm.Extensions;
using Elsa.Studio.Dashboard.Extensions;
using Elsa.Studio.Extensions;
using Elsa.Studio.Login.BlazorWasm.Extensions;
using Elsa.Studio.Login.Extensions;
using Elsa.Studio.Login.HttpMessageHandlers;
using Elsa.Studio.Options;
using Elsa.Studio.Shell;
using Elsa.Studio.Shell.Extensions;
using Elsa.Studio.Workflows.Designer.Extensions;
using Elsa.Studio.Workflows.Extensions;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.JSInterop;

// Build the host.
var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Register root components.
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.RootComponents.RegisterCustomElsaStudioElements();

// Register shell services and modules.
builder.Services.AddCore();
builder.Services.AddShell();
builder.Services.AddRemoteBackend(
    new()
    {
        ConfigureHttpClientBuilder = options =>
            options.AuthenticationHandler = typeof(AuthenticatingApiHttpMessageHandler)
    }
);
builder.Services.AddLoginModule().UseElsaIdentity();

builder.Services.AddDashboardModule();
builder.Services.AddWorkflowsModule();
builder.Services.AddShell(x => x.DisableAuthorization = true);

//builder.Services.AddSrverSideBlazor(options =>
//{
//    // Comment out the V2 activity wrapper (default).
//    //options.RootComponents.RegisterCustomElsaStudioElements();

//    // To use V1 activity wrapper layout, specify the V1 component instead:
//    options.RootComponents.RegisterCustomElsaStudioElements(
//        typeof(Elsa.Studio.Workflows.Designer.Components.ActivityWrappers.V1.EmbeddedActivityWrapper)
//    );

//    options.RootComponents.MaxJSRootComponents = 1000;
//});

//// Add this for the V1 designer theme (default is V2).
//builder.Services.Configure<DesignerOptions>(options =>
//{
//    options.DesignerCssClass = "elsa-flowchart-diagram-designer-v1";
//    options.GraphSettings.Grid.Type = "mesh";
//});

// builder.Services.AddScoped<IActivityPickerComponentProvider, AccordionActivityPickerComponentProvider>();

// Build the application.
var app = builder.Build();

// Apply client config.
var js = app.Services.GetRequiredService<IJSRuntime>();
var clientConfig = await js.InvokeAsync<JsonElement>("getClientConfig");
var apiUrl =
    clientConfig.GetProperty("apiUrl").GetString()
    ?? throw new InvalidOperationException("No API URL configured.");
app.Services.GetRequiredService<IOptions<BackendOptions>>().Value.Url = new(apiUrl);

// Run each startup task.
var startupTaskRunner = app.Services.GetRequiredService<IStartupTaskRunner>();
await startupTaskRunner.RunStartupTasksAsync();

// Run the application.
await app.RunAsync();
