using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Notes.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Notes.App.ViewModels
{
    public partial class NewCategoryViewModel : ObservableObject
    {
        private readonly NotesDbContext _db;

        public NewCategoryViewModel(NotesDbContext dbContext)
        {
            _db = dbContext;
        }

        [ObservableProperty]
        private string categoryName = string.Empty;

        [ObservableProperty]
        private string maxPriority;

        [ObservableProperty]
        bool saveIsPossible = false;

        partial void OnCategoryNameChanged(string value) => CheckSavePossibility();
        partial void OnMaxPriorityChanged(string value) => CheckSavePossibility();

        private void CheckSavePossibility()
        {
            if (!string.IsNullOrWhiteSpace(CategoryName)&& !string.IsNullOrWhiteSpace(MaxPriority))
            {
                SaveIsPossible = true;
                return;
            }
        }

        [RelayCommand]
        private async Task Save()
        {
            if (string.IsNullOrWhiteSpace(CategoryName))
            {
                await Application.Current.MainPage.DisplayAlert("Błąd", "Nazwa kategorii nie może być pusta", "OK");
                return;
            }

            try
            {
                if(!int.TryParse(MaxPriority, out int maxPriorityValue) || maxPriorityValue < 0 || maxPriorityValue > 100)
                    throw new Exception("Maksymalny priorytet musi być liczbą całkowitą z zakresu 0-100");

                if(_db.Categories.Any(x => x.Name == CategoryName))
                    throw new Exception($"Kategoria o nazwie {CategoryName} już istnieje");

                var category = new Notes.Data.Category
                {
                    Name = CategoryName,
                    MaxPriority = maxPriorityValue
                };

                _db.Categories.Add(category);
                await _db.SaveChangesAsync();

                await Toast.Make($"Kategoria \"{CategoryName}\" została zapisana!").Show();

                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Błąd", ex.Message, "OK");
            }
        }

        [RelayCommand]
        private async Task GoBack()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
