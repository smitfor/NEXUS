using System;
using System.Collections.ObjectModel;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Diplom.Services;
using DirectShowLib;
using Microsoft.AspNetCore.SignalR.Client;
using NEXUS.Interface;
using Tmds.DBus.Protocol;

namespace NEXUS.ViewModels;

// ChatViewModel.cs
public partial class ChatViewModel : ViewModelBase
{
    public ObservableCollection<VideoStreamViewModel> VideoStreams { get; } = new();
    public ObservableCollection<string> Messages { get; } = new();
    [ObservableProperty] private string? _messageText;
    [ObservableProperty] public string? _userName;
    [ObservableProperty] private bool _isConnected;
    
    private string _currentRoom = "";
    private bool _handlersRegistered = false;
    
    public ChatViewModel()
    {
        Console.OutputEncoding = new UTF8Encoding();
        var devices = DsDevice.GetDevicesOfCat(FilterCategory.VideoInputDevice);
        Console.WriteLine($"Найдено камер: {devices.Length}");
        for (int i = 0; i <devices.Length; i++)
        {
            var video = new VideoStreamViewModel(devices[i].Name);
            video.SetCameraIndex(i);
            video.OnCloseRequested+= (v) =>
            {
                VideoStreams.Remove(v);    
            };
            VideoStreams.Add(video);
            _ = video.StartCaptureAsync();
        }
    }
   
    public async Task InitializeAsync()
    {
        if (_handlersRegistered) return;
        
        var profile = await UserProfileStorage.DeserializeAsync(); 
        UserName = profile?.Name ?? "Гость";
        
        if (App.ChatService?.Connection != null)
        {
            Console.WriteLine($"Состояние подключения: {App.ChatService.Connection.State}");
            
            App.ChatService.Connection.Remove("ReceiveMessage");
            
            App.ChatService.Connection.On<string, string>("ReceiveMessage", (user, message) =>
            {
                Console.WriteLine($"ПОЛУЧЕНО : {user} - {message}");
                Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                {
                    Messages.Add($"[{DateTime.Now:HH:mm:ss}] {user}: {message}");
                });
            });
            
            _handlersRegistered = true;
            IsConnected = App.ChatService.Connection.State == HubConnectionState.Connected;
            
            // Подписываемся на изменение состояния
            App.ChatService.Connection.Reconnected += (id) =>
            {
                Avalonia.Threading.Dispatcher.UIThread.Post(() => IsConnected = true);
                return Task.CompletedTask;
            };
            
            App.ChatService.Connection.Reconnecting += (err) =>
            {
                Avalonia.Threading.Dispatcher.UIThread.Post(() => IsConnected = false);
                return Task.CompletedTask;
            };
        }
        else
        {
            Console.WriteLine("ChatService = null");
        }
    }
    
    public async Task SetRoom(string roomName)
    {
        // Убеждаемся, что инициализация выполнена
        await InitializeAsync();
        
        _currentRoom = roomName;
        Messages.Clear();
        Messages.Add($" Подключены к комнате {roomName} ===");
    }
    
    [RelayCommand]
    private async Task SendMessage()
    {
        if (string.IsNullOrWhiteSpace(MessageText)) return;
        if (string.IsNullOrWhiteSpace(_currentRoom))
        {
            Messages.Add(" Сначала подключитесь к комнате!");
            return;
        }
        
        if (App.ChatService?.Connection?.State != HubConnectionState.Connected)
        {
            Console.WriteLine("Не подключено к серверу!");
            Messages.Add(" Нет подключения к серверу");
            return;
        }
        
        try
        {
            await App.ChatService.SendMessage(_currentRoom, UserName, MessageText);
            MessageText = "";
        }
        catch (Exception ex)
        {
            Messages.Add($" Ошибка отправки: {ex.Message}");
        }
    }
}