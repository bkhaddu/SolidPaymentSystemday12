using SolidPaymentSystem.Interfaces;

namespace SolidPaymentSystem.Services
{
    public class TransactionService
    {
        private readonly IPayment _payment;
        private readonly INotification _notification;

        public TransactionService(IPayment payment, INotification notification)
        {
            _payment = payment;
            _notification = notification;
        }

        public void ProcessTransaction(decimal amount)
        {
            _payment.Pay(amount);
            _notification.Send("Your transaction was successful.");
        }
    }
}