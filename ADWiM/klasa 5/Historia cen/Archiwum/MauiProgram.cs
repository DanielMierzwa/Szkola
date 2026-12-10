using Archiwum.Models;
using Archiwum.ViewModels;
using Archiwum.Views;
using Microsoft.Extensions.Logging;

namespace Archiwum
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

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<MainViewModel>();
            builder.Services.AddTransient<ProductPage>();
            builder.Services.AddTransient<ProductViewModel>();
            builder.Services.AddSingleton<StatisticsPage>();
            builder.Services.AddSingleton<StatisticsViewModel>();
            builder.Services.AddSingleton<PricesProvider>();

            return builder.Build();
        }
    }
}
