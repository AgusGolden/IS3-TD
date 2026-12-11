using BLL.Bridge;
Console.WriteLine("=== Bridge Demo ===");
Notification a=new UrgentNotification(new EmailChannel());
Notification b=new NormalNotification(new SmsChannel());
a.Notify("cortar servicio"); b.Notify("recordatorio");