using System.Threading.Tasks;

namespace NEXUS.Interface;

public interface ISignalRService
{
   
    Task ConnectAsync(string hubUrl);
    Task DisconnectAsync();
    
    Task<string> CreateRoomAsync(string userName);
    Task JoinRoomAsync(string roomId, string userName);
    Task LeaveRoomAsync(string roomId);
    
    Task SendSignalAsync(string roomId, object signalData);
    
    Task SendMessageAsync(string roomId, string message);
}