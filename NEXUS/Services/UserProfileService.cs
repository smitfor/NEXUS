using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;

namespace Diplom.Services;

public class UserProfileStorage
{
    private const string DefaultAvatarResource = "avares://Diplom/Assets/ProfileImage.png";
    
    public string Name { get; set; } 
    public string LastName { get; set; } 
    public string? ProfileImagePath { get; set; }

    public UserProfileStorage() { }
    
    public UserProfileStorage(string name, string lastName, string? profileImagePath)
    {
        Name = name;
        LastName = lastName;
        ProfileImagePath = profileImagePath;
    }

    public async Task<Bitmap?> GetAvatarBitmapAsync()
    {
        try
        {
            if (!string.IsNullOrEmpty(ProfileImagePath) && 
                File.Exists(ProfileImagePath))
            {
                return await Task.Run(() => new Bitmap(ProfileImagePath));
            }
            return await LoadDefaultAvatarAsync();
        }
        catch
        {
            return null;
        }
    }
    private static async Task<Bitmap?> LoadDefaultAvatarAsync()
    {
        try
        {
            var uri = new Uri(DefaultAvatarResource);
            using var stream = Avalonia.Platform.AssetLoader.Open(uri);
            return new Bitmap(stream);
        }
        catch
        {
            return null;
        }
    }

    public static string? CopyAvatarToAppData(string sourceImagePath)
    {
        if (!File.Exists(sourceImagePath))
            return null;

        try
        {
            var appDataPath = Environment.GetFolderPath(
                Environment.SpecialFolder.ApplicationData);
            
            string avatarsFolder = Path.Combine(appDataPath, "Diplom", "Avatars");
            Directory.CreateDirectory(avatarsFolder);
            
            string fileName = $"avatar_{DateTime.Now:yyyyMMdd_HHmmss}{Path.GetExtension(sourceImagePath)}";
            string destPath = Path.Combine(avatarsFolder, fileName);
            
            File.Copy(sourceImagePath, destPath, true);
            
            Console.WriteLine($" Фото сохранено: {destPath}");
            return destPath;
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Ошибка копирования: {ex.Message}");
            return null;
        }
    }

    public async Task SerializeAsync()
    {
        var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        string folderPath = Path.Combine(appDataPath, "Diplom");
        string filePath = Path.Combine(folderPath, "UserProfile.json");
        
        Directory.CreateDirectory(folderPath);

        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(this, options);
       
        await File.WriteAllTextAsync(filePath, json);
        
        Console.WriteLine($" Профиль сохранен: {filePath}");
    }

    public static async Task<UserProfileStorage?> DeserializeAsync()
    {
        var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        string filePath = Path.Combine(appDataPath, "Diplom", "UserProfile.json");
        
        if (!File.Exists(filePath))
        {
            Console.WriteLine(" Файл профиля не найден");
            return null;
        }

        try
        {
            string json = await File.ReadAllTextAsync(filePath);
            var profile = JsonSerializer.Deserialize<UserProfileStorage>(json);
            
            Console.WriteLine($" Профиль загружен: {profile?.Name}");
            return profile;
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Ошибка загрузки: {ex.Message}");
            return null;
        }
    }
}