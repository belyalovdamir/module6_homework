using System;
namespace Module06homework.Observer;

public class BankObserver : IObserver
{
    public void Update(string currency, decimal rate)
    {
        if (rate > 500)
            Console.WriteLine("Банк продает " + currency);
        else
            Console.WriteLine("Банк покупает " + currency);
    }
}