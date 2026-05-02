using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Avalonia.Markup.Xaml;
using Microsoft.AspNetCore.SignalR.Client;
using NEXUS.Services;
using NEXUS.ViewModels;
using NEXUS.Views;

namespace NEXUS;

public partial class App : Application
{
    public static ConnectServer? ChatService { get; private set; }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            
            var mainWindow = new MainWindow
            {
                DataContext = new MainWindowViewModel()
            };
            
            desktop.MainWindow = mainWindow;
            
          
            mainWindow.Show();
            
            // Асинхронно инициализируем чат
            _ = InitializeChatAsync();
        }

        base.OnFrameworkInitializationCompleted();
    }
    
    private async Task InitializeChatAsync()
    {
        try
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Инициализация чата...");
            
            ChatService = new ConnectServer();
            await ChatService.InitializeAsync();
            
            if (ChatService.Connection?.State == HubConnectionState.Connected)
            {
             //   await ChatService.JoinRoom("test-room", "System");
                Console.WriteLine("Чат инициализирован");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка инициализации чата: {ex.Message}");
        }
    }

    private void DisableAvaloniaDataAnnotationValidation()
    {
        var dataValidationPluginsToRemove = BindingPlugins.DataValidators
            .OfType<DataAnnotationsValidationPlugin>().ToArray();
            
        foreach (var plugin in dataValidationPluginsToRemove)
        {
            BindingPlugins.DataValidators.Remove(plugin);
        }
    }
}