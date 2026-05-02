using System;
using System.Windows.Input;
using Avalonia.Controls;
using Avalonia.Interactivity;
using CommunityToolkit.Mvvm.Input;
using NEXUS.Services;
namespace NEXUS.Views;

public partial class MainWindow : Window
{
    ConnectServer connectServer;
    public MainWindow()
    {
        InitializeComponent();
    }
 
}