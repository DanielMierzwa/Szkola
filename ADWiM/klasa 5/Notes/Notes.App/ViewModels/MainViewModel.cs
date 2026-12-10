using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Notes.Data;

namespace Notes.App.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly NotesDbContext _db;

        public MainViewModel(NotesDbContext dbContext)
        {
            _db = dbContext;
            ReloadNotes();
        }

        public class NoteContainer
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Content { get; set; }
            public int Priority { get; set; }
            public string CategoryName { get; set; }
        }

        public ObservableCollection<NoteContainer> Notes { get; set; } = new();

        public void ReloadNotes()
        {
            Notes.Clear();
            foreach (var note in _db.Notes)
            {
                Notes.Add(new NoteContainer
                {
                    Id = note.Id,
                    Title = note.Title,
                    Content = note.Content,
                    Priority = note.Priority,
                    CategoryName = note.CategoryName
                });
            }
        }

        [RelayCommand]
        private async Task NewNote()
        {
            await Shell.Current.GoToAsync(nameof(Views.NewNotePage));
        }
    }
}
