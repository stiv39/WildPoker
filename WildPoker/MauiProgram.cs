using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using WildPoker.ViewModels;
using WildPoker.Views;
using WildPoker.Services;

namespace WildPoker
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit(options =>
                {
                    options.SetShouldEnableSnackbarOnWindows(true);
                })
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<MainPageViewModel>();

            builder.Services.AddSingleton<RulesPage>();
            builder.Services.AddSingleton<RulesPageViewModel>();

            builder.Services.AddSingleton<ShopPage>();
            builder.Services.AddSingleton<ShopPageViewModel>();

            builder.Services.AddSingleton<GamePage>();
            builder.Services.AddSingleton<GamePageViewModel>();

            builder.Services.AddScoped<IHandCalculationService, HandCalculationService>();

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
