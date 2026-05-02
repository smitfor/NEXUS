using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.AspNetCore.SignalR.Client;
using NEXUS.Services;
using NEXUS.ViewModels;

namespace NEXUS.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty]
    private string? _roomName;
    
    [ObservableProperty]
    private ChatViewModel? _chatViewModel;
    public MainWindowViewModel()
    {
        _chatViewModel = new ChatViewModel();
        CurrentPage = new ProfilViewModel();
    }
    [ObservableProperty]
    private bool _isPaneOpen = true;
        
    [ObservableProperty]
    private ViewModelBase _currentPage = new ProfilViewModel();
    
    [ObservableProperty]
    private ListItemTemplate selectedListItem;

    [RelayCommand]
    public void TriggerPane()
    {
        IsPaneOpen = !IsPaneOpen;
    }
    [RelayCommand]
    private async Task ConnectToRoom()
    {
        if (string.IsNullOrWhiteSpace(RoomName)) return;
    
        if (App.ChatService?.Connection?.State == HubConnectionState.Connected)
        {
            await App.ChatService.JoinRoom(RoomName, _chatViewModel.UserName!);
            _chatViewModel?.SetRoom(RoomName);
            CurrentPage = _chatViewModel;
        }
    }
    partial void OnSelectedListItemChanged(ListItemTemplate? value)
    {
        if (value is null) return;
        var instance = Activator.CreateInstance(value.ModelType);
        if (instance is null) return;
        CurrentPage = (ViewModelBase)instance;
        
    }
    public ObservableCollection<ListItemTemplate> Item { get; } = new()
    {
        new  ListItemTemplate(typeof(ChatViewModel)),
        new ListItemTemplate(typeof(ProfilViewModel)),
    };

}
public class ListItemTemplate
{
    public ListItemTemplate(Type type)  
    {
        ModelType = type;
        Label = type.Name.Replace("Page", "");
    }
    
    public string Label { get; set; }
    public Type ModelType { get; set; }
}