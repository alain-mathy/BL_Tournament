using BL_Tournament.Client.Security;
using BL_Tournament.Client.Services;
using BL_Tournament.Shared.Interfaces;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();

// Register the Client Authentication State Provider to intercept server shared states
builder.Services.AddScoped<AuthenticationStateProvider, PersistentClientAuthenticationStateProvider>();

// Register the HttpClient pointing to the current host domain base address
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddScoped<IAuthService, ClientAuthService>();
builder.Services.AddScoped<IUserService, ClientUserService>();
builder.Services.AddScoped<IRoleService, ClientRoleService>();
builder.Services.AddScoped<ITournamentService, ClientTournamentService>();

builder.Services.AddScoped<ToastService>();

await builder.Build().RunAsync();
