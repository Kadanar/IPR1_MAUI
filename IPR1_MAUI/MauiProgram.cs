using IPR1_MAUI.Services;
using IPR1_MAUI.Views;

namespace IPR1_MAUI;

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

        // Регистрация HTTP клиента для работы с API
        builder.Services.AddHttpClient<IRateService, RateService>();

        // Регистрация сервисов
        builder.Services.AddSingleton<IRateService, RateService>();

        // Регистрация страниц
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<ProgressPage>();
        builder.Services.AddTransient<CurrencyConverterPage>();

        return builder.Build();
    }
}