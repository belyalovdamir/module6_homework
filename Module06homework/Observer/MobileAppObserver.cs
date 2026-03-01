using System;
namespace Module06homework.Observer;

public class MobileAppObserver : IObserver
{
    public void Update(string currency, decimal rate)
    {
        Console.WriteLine("Мобильное приложение: " + currency + " = " + rate);
    }
}