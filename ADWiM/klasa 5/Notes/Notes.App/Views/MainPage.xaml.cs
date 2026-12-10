using Notes.App.ViewModels;

namespace Notes.App.Views;

public partial class MainPage : ContentPage
{
    MainViewModel _vm;
    public MainPage(MainViewModel vm)
    {
        _vm = vm;
        BindingContext = _vm;
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _vm.ReloadNotes();
    }

}
