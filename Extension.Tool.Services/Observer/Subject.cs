namespace Extension.Tool.Services.Observer;

public class Subject<T> : ISubject<T>
{
    private readonly List<IEventObserver<T>> _observers = new();

    public void Subscribe(IEventObserver<T> observer)
    {
        if (!_observers.Contains(observer))
            _observers.Add(observer);
    }

    public void Unsubscribe(IEventObserver<T> observer)
    {
        _observers.Remove(observer);
    }

    public void Notify(T data)
    {
        foreach (var observer in _observers.ToList())
            observer.Update(data);
    }
}
