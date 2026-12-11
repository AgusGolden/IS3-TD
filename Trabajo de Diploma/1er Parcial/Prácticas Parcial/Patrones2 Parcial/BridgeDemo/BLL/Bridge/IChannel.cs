namespace BLL.Bridge;
public interface IChannel{ void Send(string msg); }
public class EmailChannel:IChannel{ public void Send(string msg)=>Console.WriteLine($"[EMAIL] {msg}"); }
public class SmsChannel:IChannel{ public void Send(string msg)=>Console.WriteLine($"[SMS] {msg}"); }