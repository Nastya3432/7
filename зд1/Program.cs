using System;
public delegate void NotificationHandler(string message);
public class EmailNotifier
{
    public void SendEmail(string message)
    {
        Console.WriteLine($"[Email]: Отправка письма с текстом: \"{message}\"");
    }
}
public class SmsNotifier
{
    public void SendSms(string message)
    {
        Console.WriteLine($"[SMS]: Отправка сообщения: \"{message}\"");
    }
}
public class Program
{
    public static void Main()
    {
        EmailNotifier emailService = new EmailNotifier();
        SmsNotifier smsService = new SmsNotifier();
        Console.WriteLine("--- Одиночный вызов через делегат ---");
        NotificationHandler handler = emailService.SendEmail;
        handler("Добро пожаловать в систему!");
        Console.WriteLine("\n--- Групповая рассылка (Multicast Delegate) ---");
        handler += smsService.SendSms;
        handler("Ваш заказ успешно оформлен.");
        Console.WriteLine("\n--- После удаления одного обработчика ---");
        handler -= emailService.SendEmail;
        handler("Эта новость придет только по SMS.");
    }
}
