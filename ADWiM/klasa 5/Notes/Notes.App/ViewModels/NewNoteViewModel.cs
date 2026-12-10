using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Notes.Data;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Notes.App.ViewModels
{
    public partial class NewNoteViewModel : ObservableObject
    {
        private readonly NotesDbContext _db;
        public ObservableCollection<Category> Categories { get; set; } = new();
        [ObservableProperty]
        Category selectedCategory;
        [ObservableProperty]
        int maxValue=10;
        [ObservableProperty]
        bool sliderActive = false;

        [ObservableProperty]
        bool saveIsPossible = false;

        public NewNoteViewModel(NotesDbContext dbContext)
        {
            _db = dbContext;
            foreach(var category in _db.Categories)
            {
                Categories.Add(category);
            }

        }

        partial void OnSelectedCategoryChanged(Category value)
        {
            SliderActive = true;
            MaxValue = value.MaxPriority;
            CheckSavePossibility();
        }
        partial void OnTitleChanged(string value ) => CheckSavePossibility();
        partial void OnContentChanged(string value) => CheckSavePossibility();
        [ObservableProperty]
        private string title = string.Empty;

        [ObservableProperty]
        private string content = string.Empty;

        [ObservableProperty]
        private int priority = 0;

        [ObservableProperty]
        private string categoryName = string.Empty;
        private void CheckSavePossibility()
        {
            if(!string.IsNullOrWhiteSpace(Title)&& !string.IsNullOrWhiteSpace(Content) && SelectedCategory!=null)
            {
                SaveIsPossible = true;
            }    
        }

        

        [RelayCommand]
        private async Task Save()
        {
            if (string.IsNullOrWhiteSpace(Title))
            {
                await Application.Current.MainPage.DisplayAlert("Błąd", "Tytuł nie może być pusty", "OK");
                return;
            }

            try
            {
                var note = new Note
                {
                    Title = Title,
                    Content = Content,
                    Priority = Priority,
                    Category = SelectedCategory
                };

                _db.Notes.Add(note);
                await _db.SaveChangesAsync();

                await Toast.Make($"Notacja \"{Title}\" została zapisana!").Show();

                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Błąd", $"Nie udało się zapisać notatki: {ex.Message}", "OK");
            }
        }

        [RelayCommand]
        private async Task GoBack()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
