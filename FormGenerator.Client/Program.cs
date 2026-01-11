using FormGenerator.Client;
using FormGenerator.Client.Services;
using System.Net.Http;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Syncfusion.Blazor;
using Blazored.LocalStorage;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Ngo9BigBOggjHTQxAR8/V1NCaF1cWmhIfEx1RHxQdld5ZFRHallYTnNWUj0eQnxTdEFjXnxecXxVRWNZWUx/Vg==");

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Auth Services
builder.Services.AddBlazoredLocalStorage();
builder.Services.AddScoped<RoleService>();
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthenticationStateProvider>();
builder.Services.AddScoped<JwtAuthorizationHandler>();
builder.Services.AddAuthorizationCore();

// Configure HttpClient with JwtAuthorizationHandler
builder.Services.AddHttpClient("FormGenerator.API", client => client.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress))
    .AddHttpMessageHandler<JwtAuthorizationHandler>();

builder.Services.AddHttpClient("FormGenerator.Auth", client => client.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress));

builder.Services.AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("FormGenerator.API"));

builder.Services.AddSyncfusionBlazor();

await builder.Build().RunAsync();
