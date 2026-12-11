namespace BLL.Bridge;
public abstract class Notification{ protected IChannel _ch; protected Notification(IChannel ch){_ch=ch;} public abstract void Notify(string text); }
public class UrgentNotification:Notification{ public UrgentNotification(IChannel ch):base(ch){} public override void Notify(string text)=>_ch.Send($"URGENTE: {text.ToUpper()}"); }
public class NormalNotification:Notification{ public NormalNotification(IChannel ch):base(ch){} public override void Notify(string text)=>_ch.Send($"Normal: {text}"); }