using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace NEXUS.ViewModels;

public partial class ChatViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _messageText;

    [RelayCommand]
    private void SendMessage()
    {
        
    }
}