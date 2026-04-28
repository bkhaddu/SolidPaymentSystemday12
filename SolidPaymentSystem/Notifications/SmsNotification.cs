using SolidPaymentSystem.Interfaces;

namespace SolidPaymentSystem.Notifications
{
    public class SmsNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"SMS Notification: {message}");
        }
    }
}