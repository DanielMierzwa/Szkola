using Notes.App.ViewModels;

namespace Notes.App.Views;

public partial class NewNotePage : ContentPage
{
	public NewNotePage(NewNoteViewModel vm)
	{
        BindingContext = vm;
        InitializeComponent();
	}
}