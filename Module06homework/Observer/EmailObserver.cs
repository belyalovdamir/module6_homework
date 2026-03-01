using System;
namespace Module06homework.Observer;

public class EmailObserver : IObserver
{
    public void Update(string currency, decimal rate)
    {
        Console.WriteLine("Email уведомление: " + currency + " = " + rate);
    }
}