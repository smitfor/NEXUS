using System;
using System.Threading.Tasks;
using NEXUS.Interface;
using Microsoft.AspNetCore.SignalR.Client;

namespace NEXUS;

public class ClientSignal : ISignalRService
{
    private HubConnection _connection; 
    public async Task ConnectAsync(string hubUrl)
    {
        _connection = new HubConnectionBuilder()
            .WithUrl(hubUrl)
            .Build();
        await _connection.StartAsync();
    }

    public async Task DisconnectAsync()
    {
        if (_connection != null)
            await _connection.StopAsync();
    }

    public Task<string> CreateRoomAsync(string userName)
    {
        return Task.FromResult($"ROOM {Guid.NewGuid().ToString("N")[..6]}");
    }

    public async Task JoinRoomAsync(string roomId, string userName)
    {
        if (_connection == null) 
            throw new  InvalidOperationException("Connection is already established");
        
        await _connection.InvokeAsync("JoinRoom", roomId, userName);
    }

    public async Task LeaveRoomAsync(string roomId)
    {
        if (_connection != null)
            await _connection.InvokeAsync("LeaveRoom", roomId); 
    }

    public async Task SendSignalAsync(string roomId, object signalData)
    {
        if(_connection != null)
        await _connection.InvokeAsync("RelaySignal",roomId,signalData);
    }

    public async Task SendMessageAsync(string roomId, string message)
    {
        if(_connection != null)
        await _connection.InvokeAsync("SendMessage", roomId, message);
    }
}