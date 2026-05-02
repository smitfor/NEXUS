using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Diplom.Services;
using NEXUS.ViewModels;

namespace NEXUS.ViewModels;

public partial class ProfilViewModel : ViewModelBase 
{
    [ObservableProperty]
    private string _name = "";
    
    [ObservableProperty]
    private string _lastName = "";
    
    [ObservableProperty]
    private Bitmap? _avatarBitmap;
    
    private UserProfileStorage? _currentProfile;

    public ProfilViewModel()
    {
        _ = LoadProfileAsync();
    }
    
    private async Task LoadProfileAsync()
    {
        _currentProfile = await UserProfileStorage.DeserializeAsync();
        
        if (_currentProfile != null)
        {
            Name = _currentProfile.Name;
            LastName = _currentProfile.LastName;
       
            AvatarBitmap = await _currentProfile.GetAvatarBitmapAsync();
        }
        else
        {
            _currentProfile = new UserProfileStorage();
            Name = _currentProfile.Name;
            LastName = _currentProfile.LastName;
        }
        
    }

    [RelayCommand]
    private async Task SelectAvatarAsync()
    {
        var lifetime = Avalonia.Application.Current?.ApplicationLifetime
            as IClassicDesktopStyleApplicationLifetime;

        var topLevel = TopLevel.GetTopLevel(lifetime?.MainWindow);
        if (topLevel is null) return;

        var files = await topLevel.StorageProvider.OpenFilePickerAsync(
            new FilePickerOpenOptions
            {
                Title = "Выберите фото профиля",
                AllowMultiple = false,
                FileTypeFilter = new[]
                {
                    new FilePickerFileType("Изображения")
                    {
                        Patterns = new[] { "*.png", "*.jpg", "*.jpeg", "*.bmp" }
                    }
                }
            });

        if (files.Count == 0) return;
        
        try
        {
            var selectedFile = files[0];
            string sourcePath = selectedFile.Path.LocalPath;

            string? savedPath = UserProfileStorage.CopyAvatarToAppData(sourcePath);
            
            if (!string.IsNullOrEmpty(savedPath) && _currentProfile != null)
            {
                _currentProfile.ProfileImagePath = savedPath;
                AvatarBitmap = new Bitmap(savedPath);
                await SaveProfileAsync();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Ошибка: {ex.Message}");
        }
    }
    
    [RelayCommand]
    private async Task SaveProfileAsync()
    {
        if (_currentProfile != null)
        {
            _currentProfile.Name = Name;
            _currentProfile.LastName = LastName;
            await _currentProfile.SerializeAsync();
        }
    }
    
    [RelayCommand]
    private async Task ResetAvatarAsync()
    {
        if (_currentProfile != null)
        {
            _currentProfile.ProfileImagePath = null;
            await LoadProfileAsync(); 
        }
    }
}