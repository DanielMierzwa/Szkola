using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Gallery.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Text.Json;

namespace Gallery.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        public string title;
        [ObservableProperty]
        public string desc;
        [ObservableProperty]
        public int likesCount;
        [ObservableProperty]
        public string imageSrc;
        List<PictureInfo> _pictureInfos = new();
        public ObservableCollection<string> Infos { get; set; } = new();
        private int index = 0;
        public MainViewModel()
        {
            Stream stream = FileSystem.OpenAppPackageFileAsync("pictures.json").GetAwaiter().GetResult(); ;
            _pictureInfos = JsonSerializer.Deserialize<List<PictureInfo>>(stream)!;
            ReadPicture();
        }
        [RelayCommand]
        public void Next()
        {
            index++;
            if(index>=_pictureInfos.Count)
            {
                index = 0;
            }
            ReadPicture();
        }
        [RelayCommand]
        public void Previous()
        {
            index--;
            if (index < 0)
            {
                index = _pictureInfos.Count-1;
            }
            ReadPicture();
        }
        public void ReadPicture()
        {
            Title = _pictureInfos[index].Title;
            Desc = _pictureInfos[index].Description;
            ImageSrc = $"img_{index}.png";
            LikesCount = _pictureInfos[index].likesCount;
        }
        [RelayCommand]
        public void Like()
        {
            _pictureInfos[index].Like();
            LikesCount = _pictureInfos[index].likesCount;
        }
        [RelayCommand]
        public void Dislike()
        {
            _pictureInfos[index].Dislike();
            LikesCount = _pictureInfos[index].likesCount;
        }

        [RelayCommand]
        public void Localization()
        {
            Shell.Current.DisplayAlertAsync("Lokalizacja", _pictureInfos[index].City, "OK");
        }
    }
}



