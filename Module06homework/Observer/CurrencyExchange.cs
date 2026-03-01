using System;
using System.Collections.Generic;
namespace Module06homework.Observer;

public class CurrencyExchange : ISubject
{
    private List<IObserver> observers = new List<IObserver>();
    public void Attach(IObserver observer)
    {
        observers.Add(observer);
        Console.WriteLine("Наблюдатель добавлен");
    }

    public void Detach(IObserver observer)
    {
        observers.Remove(observer);
        Console.WriteLine("Наблюдатель удален");
    }
    public void SetRate(string currency, decimal rate)
    {
        Console.WriteLine("Курс " + currency + " изменен на " + rate);
        Notify(currency, rate);
    }
    public void Notify(string currency, decimal rate)
    {
        foreach (var observer in observers)
        {
            observer.Update(currency, rate);
        }
    }
}