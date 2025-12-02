using Frontend;
using Frontend.Client;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

var backendUrl = builder.Configuration["BackendUrl"];
if (string.IsNullOrEmpty(backendUrl))
{
    throw new InvalidOperationException("BackendUrl no está configurado en appsettings.json.");
}

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// 1. Configurar y registrar el HttpClient base
builder.Services.AddHttpClient("Backend", client => client.BaseAddress = new Uri(backendUrl));

// 2. Inyectar el ApiClient usando el HttpClient y configurando System.Text.Json
builder.Services.AddScoped(sp =>
{
    var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
    var httpClient = httpClientFactory.CreateClient("Backend");

    // Crear el ApiClient y pasarle el HttpClient.
    return new ApiClient(httpClient);
});

await builder.Build().RunAsync();