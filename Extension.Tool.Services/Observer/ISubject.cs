namespace Extension.Tool.Services.Observer;

public interface ISubject<T>
{
    void Subscribe(IEventObserver<T> observer);
    void Unsubscribe(IEventObserver<T> observer);
    void Notify(T data);
}
