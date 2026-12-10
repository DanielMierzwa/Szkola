using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Notes.Data;
using Notes.App.Views;
using Notes.App.ViewModels;

namespace Notes.App
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder.UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });
            builder.Services.AddDbContext<NotesDbContext>();

            builder.Services.AddSingleton<MainViewModel>();
            builder.Services.AddSingleton<CategoryViewModel>();
            builder.Services.AddTransient<NewCategoryViewModel>();
            builder.Services.AddTransient<NewNoteViewModel>();

            builder.Services.AddSingleton<MainPage>();
            builder.Services.AddSingleton<CategoryPage>();
            builder.Services.AddTransient<NewCategoryPage>();
            builder.Services.AddTransient<NewNotePage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            var app =  builder.Build();

            using(var scope= app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<NotesDbContext>();
                db.Database.Migrate();
            }

            return app;
        }
    }
}
