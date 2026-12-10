using Microsoft.Extensions.DependencyInjection;

namespace mobilna
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(LosowaniePage), typeof(LosowaniePage));
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}