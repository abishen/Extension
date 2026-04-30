using Extension.Tool.Services.Observer;

namespace Extension.Tool.Test;

[TestFixture]
public class ObserverTests
{
    private Subject<string> _subject = null!;

    [SetUp]
    public void Setup()
    {
        _subject = new Subject<string>();
    }

    [Test]
    public void Subscribe_Observer_ReceivesNotifications()
    {
        var received = new List<string>();
        var observer = new TestObserver<string>(data => received.Add(data));
        _subject.Subscribe(observer);

        _subject.Notify("hello");

        Assert.That(received, Is.EqualTo(new[] { "hello" }));
    }

    [Test]
    public void Unsubscribe_Observer_StopsReceivingNotifications()
    {
        var received = new List<string>();
        var observer = new TestObserver<string>(data => received.Add(data));
        _subject.Subscribe(observer);
        _subject.Unsubscribe(observer);

        _subject.Notify("hello");

        Assert.That(received, Is.Empty);
    }

    [Test]
    public void Notify_MultipleObservers_AllReceiveData()
    {
        var received1 = new List<string>();
        var received2 = new List<string>();
        var observer1 = new TestObserver<string>(data => received1.Add(data));
        var observer2 = new TestObserver<string>(data => received2.Add(data));
        _subject.Subscribe(observer1);
        _subject.Subscribe(observer2);

        _subject.Notify("event");

        Assert.That(received1, Is.EqualTo(new[] { "event" }));
        Assert.That(received2, Is.EqualTo(new[] { "event" }));
    }

    [Test]
    public void Subscribe_SameObserverTwice_ReceivesOnlyOneNotification()
    {
        var count = 0;
        var observer = new TestObserver<string>(_ => count++);
        _subject.Subscribe(observer);
        _subject.Subscribe(observer);

        _subject.Notify("event");

        Assert.That(count, Is.EqualTo(1));
    }
}

public class TestObserver<T> : IEventObserver<T>
{
    private readonly Action<T> _action;

    public TestObserver(Action<T> action)
    {
        _action = action;
    }

    public void Update(T data) => _action(data);
}
