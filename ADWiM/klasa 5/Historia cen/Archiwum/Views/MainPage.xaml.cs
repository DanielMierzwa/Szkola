using Archiwum.Models;
using Archiwum.ViewModels;

namespace Archiwum.Views
{
    public partial class MainPage : ContentPage
    {

        public MainPage(MainViewModel vm, PricesProvider pp)
        {
            BindingContext = vm;
            vm.pp = pp;
            InitializeComponent();
        }

    }
}
