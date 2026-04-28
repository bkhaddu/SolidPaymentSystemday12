using SolidPaymentSystem.Interfaces;

namespace SolidPaymentSystem.PaymentMethods
{
    public class UpiPayment : IPayment
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Payment of ₹{amount} done using UPI.");
        }
    }
}