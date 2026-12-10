using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Notes.Data;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Notes.App.ViewModels
{
    public partial class CategoryViewModel : ObservableObject
    {
        private readonly NotesDbContext _db;
        public CategoryViewModel(NotesDbContext dbContext)
        {
            _db = dbContext;
            ReloadCategories();
        }
        public class CategoryContainer()
        {
            public string Name { get; set; }
            public int MaxPriority { get; set; }
            public int NotesCount { get; set; }
        }
        public ObservableCollection<CategoryContainer> Categories { get; set; } = new();
        public void ReloadCategories() 
        {
            Categories.Clear();
            foreach (var category in _db.Categories)
            {
                Categories.Add(new CategoryContainer
                {
                    Name = category.Name,
                    MaxPriority = category.MaxPriority,
                    NotesCount = category.Notes.Count
                });
            }
        }

        [RelayCommand]
        private async Task NewCategory()
        {
            await Shell.Current.GoToAsync(nameof(Views.NewCategoryPage));
        }
    }
}
