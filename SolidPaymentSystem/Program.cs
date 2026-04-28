using SolidPaymentSystem.Interfaces;
using SolidPaymentSystem.PaymentMethods;
using SolidPaymentSystem.Notifications;
using SolidPaymentSystem.Services;

Console.WriteLine("=== SOLID Payment System ===");
Console.WriteLine("Choose Payment Method:");
Console.WriteLine("1. UPI");
Console.WriteLine("2. Card");
Console.WriteLine("3. Net Banking");

Console.Write("Enter choice: ");
int choice = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter amount: ");
decimal amount = Convert.ToDecimal(Console.ReadLine());

IPayment payment;

switch (choice)
{
    case 1:
        payment = new UpiPayment();
        break;

    case 2:
        payment = new CardPayment();
        break;

    case 3:
        payment = new NetBankingPayment();
        break;

    default:
        Console.WriteLine("Invalid choice. UPI selected by default.");
        payment = new UpiPayment();
        break;
}

INotification notification = new SmsNotification();

TransactionService transaction = new TransactionService(payment, notification);
transaction.ProcessTransaction(amount);

Console.WriteLine("Transaction completed.");
Console.ReadLine();