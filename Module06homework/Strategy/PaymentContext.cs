using System;
namespace Module06homework.Strategy;

public class PaymentContext
{
    private IPaymentStrategy? _strategy;

    public void SetStrategy(IPaymentStrategy strategy)
    {
        _strategy = strategy;
    }
    public void ExecutePayment(decimal amount)
    {
        if (_strategy == null)
            throw new Exception("((Стратегия оплаты не выбрана))");

        _strategy.Pay(amount);
    }
}