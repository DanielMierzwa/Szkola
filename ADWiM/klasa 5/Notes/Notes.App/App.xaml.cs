using Microsoft.Extensions.DependencyInjection;

namespace Notes.App
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            UserAppTheme = AppTheme.Light;
            Routing.RegisterRoute(nameof(Views.NewNotePage), typeof(Views.NewNotePage));
            Routing.RegisterRoute(nameof(Views.NewCategoryPage), typeof(Views.NewCategoryPage));
            Routing.RegisterRoute(nameof(Views.CategoryPage), typeof(Views.CategoryPage));
            Routing.RegisterRoute(nameof(Views.MainPage), typeof(Views.MainPage));
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}