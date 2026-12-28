using System.Reflection;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.JSInterop;
using WildPoker.Services;
using WildPoker.ViewModels;
using WildPoker.Web;
using WildPoker.Web.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");

builder.Services.AddSingleton<MainPageViewModel>();
builder.Services.AddSingleton<GamePageViewModel>();
builder.Services.AddTransient<ShopPageViewModel>();
builder.Services.AddTransient<ScoresPageViewModel>();

builder.Services.AddSingleton<IHandCalculationService, HandCalculationService>();
builder.Services.AddSingleton<IFlagService, FlagService>();
builder.Services.AddSingleton<LeaderboardService>();
builder.Services.AddSingleton<IScoreService, WebScoreService>();
builder.Services.AddSingleton<IScoreStorage, BrowserScoreStorage>();

builder.Services.AddSingleton<GameScript>();
builder.Services.AddSingleton<NicknameService>();
builder.Services.AddSingleton<WebNavigationService>();
builder.Services.AddSingleton<INavigationService>(x => x.GetRequiredService<WebNavigationService>());
builder.Services.AddSingleton<WebToastService>();
builder.Services.AddSingleton<IToastService>(x => x.GetRequiredService<WebToastService>());

var host = builder.Build();

// Browsers can keep an old game.js for a while after an update. The version in the address, which contains the commit,
// makes sure that the script always belongs to this build of the game.
var version = typeof(App).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion;
await host.Services.GetRequiredService<IJSRuntime>().InvokeVoidAsync("import", $"./game.js?v={Uri.EscapeDataString(version)}");

await host.RunAsync();
