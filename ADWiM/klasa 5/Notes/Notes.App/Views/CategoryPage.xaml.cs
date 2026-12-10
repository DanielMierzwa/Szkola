using Notes.App.ViewModels;

namespace Notes.App.Views;

public partial class CategoryPage : ContentPage
{
	private CategoryViewModel _vm;
    public CategoryPage(CategoryViewModel vm)
	{
        _vm = vm;
        BindingContext = _vm;
        InitializeComponent();
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _vm.ReloadCategories();
    }
}