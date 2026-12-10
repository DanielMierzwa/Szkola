using mobilna.ViewModels;

namespace mobilna;

public partial class LosowaniePage : ContentPage
{
	public LosowaniePage(LosowanieViewModel vm)
	{
		BindingContext = vm;
		InitializeComponent();
	}
}