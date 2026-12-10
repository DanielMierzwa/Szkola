using Archiwum.Models;
using Archiwum.ViewModels;
namespace Archiwum.Views;

public partial class StatisticsPage : ContentPage
{
	public StatisticsPage(StatisticsViewModel vm, PricesProvider pp)
	{
		BindingContext = vm;
		vm.pp = pp;
        InitializeComponent();
	}
}