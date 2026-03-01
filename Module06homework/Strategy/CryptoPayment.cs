using System;
namespace Module06homework.Strategy;

public class CryptoPayment : IPaymentStrategy
{
    public void Pay(decimal amount)
    {
        Console.WriteLine("Оплата криптовалютой: " + amount);
    }
}