using System;
using Module06homework.Strategy;
using Module06homework.Observer;

class Program
{
    static void Main()
    {
        RunStrategy();
        Console.WriteLine("\n-----------------\n");
        RunObserver();
    }

    static void RunStrategy()
    {
        PaymentContext context = new PaymentContext();
        Console.WriteLine("Выберите способ оплаты: 1 - Карта, 2 - PayPal, 3 - Криптовалюта");
        string choice = Console.ReadLine()!;
        Console.WriteLine("Введите сумму:");
        decimal amount = decimal.Parse(Console.ReadLine()!);
        if (choice == "1")
            context.SetStrategy(new CreditCardPayment());
        else if (choice == "2")
            context.SetStrategy(new PayPalPayment());
        else if (choice == "3")
            context.SetStrategy(new CryptoPayment());
        else
            throw new Exception("((Неверный способ оплаты))");

        context.ExecutePayment(amount);
    }
    static void RunObserver()
    {
        CurrencyExchange exchange = new CurrencyExchange();
        IObserver mobile = new MobileAppObserver();
        IObserver email = new EmailObserver();
        IObserver bank = new BankObserver();
        exchange.Attach(mobile);
        exchange.Attach(email);
        exchange.Attach(bank);
        exchange.SetRate("USD", 480);
        exchange.SetRate("USD", 520);
        exchange.Detach(email);
        exchange.SetRate("EUR", 530);
    }
}