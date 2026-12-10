
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace mobilna.ViewModels
{
    //await Shell.Current.GoToAsync($"{nameof(LosowaniePage)}?liczbaKosci={LiczbaKosci}&uwzgledniaZero={uwzgledniaZero}");
    [QueryProperty(nameof(iloscKosci), "liczbaKosci")]
    [QueryProperty(nameof(uwzgledniaZero), "uwzgledniaZero")]
    public partial class LosowanieViewModel : ObservableObject
    {
        [ObservableProperty]
        public DateTime czas;
        public int iloscKosci;
        public bool uwzgledniaZero;
        [ObservableProperty]
        public string dateString = "";
        public ObservableCollection<int> WynikiRzutow { get; set; } = new ObservableCollection<int> { 1, 2, 3,4,5,6,7,9,0 };
        [ObservableProperty]
        int wylosowanaWartosc = 6;

        [ObservableProperty]
        int godzina=12;
        [ObservableProperty]
        int minuta=28;
        [ObservableProperty]
        int sekunda=33;
        [ObservableProperty]
        int milisekunda=543;

        public LosowanieViewModel()
        {
            Losowanie();
        }

        
        public void Losowanie()
        {
            iloscKosci = Preferences.Get("liczbaKosci", 0);
            uwzgledniaZero = Preferences.Get("uwzgledniaZero", false);
            WynikiRzutow.Clear();
            Random obiektLosujacy = new();
            WylosowanaWartosc = 0;
            List<int> wyniki = new();
            for (int i = 0; i < iloscKosci; i++)
            {
                if (uwzgledniaZero)
                    wyniki.Add(obiektLosujacy.Next(0, 7));
                else
                    wyniki.Add(obiektLosujacy.Next(1, 7));
                WylosowanaWartosc += wyniki.Last();
            }
            WynikiRzutow = new ObservableCollection<int>(wyniki);
            UstawCzas();
        }

        public void UstawCzas()
        {
            Czas = DateTime.Now;
            Godzina = Czas.Hour;
            Minuta = Czas.Minute;
            Sekunda = Czas.Second;
            Milisekunda = Czas.Millisecond;
            DateString = Czas.ToString("HH:mm:ss.fff");
        }
        [RelayCommand]
        public async Task LosujPonownie()
        {
            Losowanie();
        }

        [RelayCommand]
        public async Task Wroc()
        {
            await Shell.Current.GoToAsync("..");
        }



    }
}
