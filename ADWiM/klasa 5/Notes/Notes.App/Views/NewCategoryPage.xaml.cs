using Notes.App.ViewModels;

namespace Notes.App.Views;

public partial class NewCategoryPage : ContentPage
{
	public NewCategoryPage(NewCategoryViewModel vm)
	{
        BindingContext = vm;
        InitializeComponent();
	}
}