using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace mobilna.ViewModels
{
    public partial class MainViewModel:ObservableObject
    {
        [ObservableProperty]
        int liczbaKosci = 1;

        [ObservableProperty]
        bool uwzgledniaZero=false;

        [RelayCommand]
        public async Task Losuj()
        {
            Preferences.Set("liczbaKosci", LiczbaKosci);
            Preferences.Set("uwzgledniaZero", uwzgledniaZero);
            await Shell.Current.GoToAsync(nameof(LosowaniePage));
        }
    }
}
