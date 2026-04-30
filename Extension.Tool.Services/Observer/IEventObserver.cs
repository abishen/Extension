namespace Extension.Tool.Services.Observer;

public interface IEventObserver<T>
{
    void Update(T data);
}
