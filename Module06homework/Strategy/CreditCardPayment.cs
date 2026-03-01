using System;
namespace Module06homework.Strategy;

public class CreditCardPayment : IPaymentStrategy
{
    public void Pay(decimal amount)
    {
        Console.WriteLine("Оплата банковской картой: " + amount);
    }
}