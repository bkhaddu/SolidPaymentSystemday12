using SolidPaymentSystem.Interfaces;

namespace SolidPaymentSystem.PaymentMethods
{
    public class NetBankingPayment : IPayment
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Payment of ₹{amount} done using Net Banking.");
        }
    }
}