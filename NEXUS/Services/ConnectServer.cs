using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Logging;
using Tmds.DBus.Protocol;

namespace NEXUS.Services;

public class ConnectServer
{
    public HubConnection Connection { get; private set; }

    public async Task InitializeAsync()
    {
        Console.OutputEncoding = Encoding.UTF8;
        try
        {
            Connection = new HubConnectionBuilder()
                .WithUrl("http://localhost:5015/chatHub")
                .WithAutomaticReconnect()
                .ConfigureLogging(logging =>
                {
                    logging.SetMinimumLevel(LogLevel.Debug);
                })
                .Build();

            await Connection.StartAsync();
            Console.WriteLine("Connected to server!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Connection error: {ex}");
        }
    }
    public async Task JoinRoom(string room, string user)
    {
        await Connection.InvokeAsync("JoinRoom", room, user);
    }
    public async Task SendMessage(string roomName, string user, string message)
    {
        await Connection.InvokeAsync("SendMessage", roomName, user, message);
    }
    
}