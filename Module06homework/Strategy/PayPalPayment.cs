using System;
namespace Module06homework.Strategy;

public class PayPalPayment : IPaymentStrategy
{
    public void Pay(decimal amount)
    {
        Console.WriteLine("Оплата через PayPal: " + amount);
    }
}