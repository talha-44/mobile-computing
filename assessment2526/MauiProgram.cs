using Microsoft.Extensions.Logging;
using assessment2526.Services;
using assessment2526.ViewModels;
using assessment2526.Views;
using Plugin.Maui.OCR;

namespace assessment2526
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton<ProfileStorageService>();

            builder.Services.AddTransient<OnboardingViewModel>();
            builder.Services.AddTransient<DashboardViewModel>();

            builder.Services.AddTransient<OnboardingPage>();
            builder.Services.AddTransient<MainPage>();

            builder.Services.AddSingleton<AppShell>();

            builder.Services.AddSingleton(OcrPlugin.Default);

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}