using NationsCities.Components;
using NationsCities.Hubs;
using Microsoft.AspNetCore.DataProtection;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

var polishCulture = new CultureInfo("pl-PL");
CultureInfo.DefaultThreadCurrentCulture = polishCulture;
CultureInfo.DefaultThreadCurrentUICulture = polishCulture;

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddCircuitOptions(options =>
    {
        // Keep disconnected circuits alive longer for mobile resume scenarios
        options.DisconnectedCircuitRetentionPeriod = TimeSpan.FromMinutes(3);
    });
builder.Services.AddSignalR(options =>
{
    options.ClientTimeoutInterval = TimeSpan.FromMinutes(2);
    options.KeepAliveInterval = TimeSpan.FromSeconds(15);
});

builder.Services.AddSingleton<NationsCities.Services.RoomService>();
builder.Services.AddSingleton<NationsCities.Services.GameService>();
builder.Services.AddScoped<NationsCities.Services.ClientGameStateService>();
builder.Services.AddHostedService<NationsCities.Services.RoomCleanupService>();

// A fixed application name: by default Data Protection keys on the content root, and every deploy
// runs from a new releases/<sha> directory, so each release named the antiforgery cookie anew and
// browsers kept the old ones until the request headers outgrew Caddy's limit (431).
builder.Services.AddDataProtection().SetApplicationName("NationsCities");

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapHub<GameHub>("/gamehub");

app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();
