using Archiwum.Models;
using Archiwum.ViewModels;

namespace Archiwum.Views;

public partial class ProductPage : ContentPage
{
	public ProductPage(ProductViewModel vm)
	{
		BindingContext = vm;
		InitializeComponent();
	}
}