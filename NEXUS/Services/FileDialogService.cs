using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;

namespace NEXUS;

public class FileDialogService 
{
    private readonly Window _mainWindow;

    FileDialogService(Window mainWindow)
    {
        _mainWindow = mainWindow;
    }
    public async Task<string> ? OpenFileAsync()
    {
        var dialog = new OpenFileDialog();
        dialog.Filters.Add(new FileDialogFilter() { Name = "Images", Extensions = { "png", "jpg", "jpeg" } });
        dialog.AllowMultiple = false;

        var results = await dialog.ShowAsync(_mainWindow);
        return results?.FirstOrDefault();
    }
}