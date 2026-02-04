using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NEXUS.ViewModels;

namespace NEXUS.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty]
    private bool _isPaneOpen = true;

    [ObservableProperty]
    private ViewModelBase _currentPage = new ProfilViewModel();
    
    [ObservableProperty]
    private ListItemTemplate selectedListItem;

    partial void OnSelectedListItemChanged(ListItemTemplate? value)
    {
        if (value is null) return;
        var instance = Activator.CreateInstance(value.ModelType);
        if (instance is null) return;
        CurrentPage = (ViewModelBase)instance;
        
    }
    public ObservableCollection<ListItemTemplate> Item { get; } = new()
    {
        new ListItemTemplate(typeof(ProfilViewModel)),
        new  ListItemTemplate(typeof(ChatViewModel)),
        new ListItemTemplate(typeof(VideoViewModel)),
    };
    [RelayCommand]
    public void TriggerPane()
    {
        IsPaneOpen = !IsPaneOpen;
    }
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