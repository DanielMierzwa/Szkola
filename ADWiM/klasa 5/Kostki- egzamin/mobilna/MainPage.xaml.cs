using mobilna.ViewModels;

namespace mobilna
{
    public partial class MainPage : ContentPage
    {

        public MainPage(MainViewModel vm)
        {
            BindingContext = vm;
            InitializeComponent();
        }

    }
}
