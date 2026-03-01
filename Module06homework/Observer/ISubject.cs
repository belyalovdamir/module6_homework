namespace Module06homework.Observer;

public interface ISubject
{
    void Attach(IObserver observer);
    void Detach(IObserver observer);
    void Notify(string currency, decimal rate);
}