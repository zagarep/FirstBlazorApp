using System;
namespace DI
{
    
    public interface IMessageService
    {
        void SendMessage(string message);
    }
    public class EmailService : IMessageService
    {
        public void SendMessage(string message)
        {
            Console.WriteLine($"Email send : {message}");
        }
    }
    public class SmsService : IMessageService
    {
        public void SendMessage(string message)
        {
            Console.WriteLine($"SMS Send : {message}");
        }
    }
    public class Notification
    {
        private readonly IMessageService _messageService;
        public Notification(IMessageService messageService)
        {
            _messageService = messageService;
        }
        public void Notify(string message)
        {
            _messageService.SendMessage(message);
        }
    }
    public class Program
    {
        static void Main(string[] args)
        {
            IMessageService emailServices = new EmailService();
            Notification notification = new Notification(emailServices);
            notification.Notify("Hello via Email!");

            IMessageService smsServices = new SmsService();
            Notification smsNotification = new Notification(smsServices);
            smsNotification.Notify("hello via SMS");
        }
    }
}
