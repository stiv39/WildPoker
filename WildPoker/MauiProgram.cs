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
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("MaterialIcons-Regular.ttf", "MaterialIconsRegular");
                    fonts.AddFont("MaterialIconsOutlined-Regular.otf", "MaterialIconsOutlined");
                });

            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<MainPageViewModel>();

            builder.Services.AddSingleton<RulesPage>();
            builder.Services.AddSingleton<RulesPageViewModel>();

            builder.Services.AddTransient<ScoresPage>();
            builder.Services.AddTransient<ScoresPageViewModel>();

            builder.Services.AddTransient<ShopPage>();
            builder.Services.AddTransient<ShopPageViewModel>();

            builder.Services.AddSingleton<GamePage>();
            builder.Services.AddSingleton<GamePageViewModel>();

            builder.Services.AddScoped<IHandCalculationService, HandCalculationService>();
            builder.Services.AddSingleton<IFlagService, FlagService>();
            builder.Services.AddSingleton(Preferences.Default);
            builder.Services.AddSingleton<IScoreStorage, PreferencesScoreStorage>();
            builder.Services.AddSingleton<IScoreService, ScoreService>();
            builder.Services.AddSingleton<INavigationService, ShellNavigationService>();
            builder.Services.AddSingleton<IToastService, ToastService>();

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
