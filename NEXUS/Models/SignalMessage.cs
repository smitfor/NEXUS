namespace NEXUS.Models;

public class SignalMessage
{
    public string Type { get; set; }        
    public object Data { get; set; }
    public string FromUserId { get; set; }
    public string ToUserId { get; set; }
}