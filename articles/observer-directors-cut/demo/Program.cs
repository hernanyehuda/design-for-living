public interface ISubject
{
   void AddObserver(IObserver observer);

   void RemoveObserver(IObserver observer);

   void Notify();
}

public class Subject : ISubject
{
     public int State { get; set; } = 0;
     private List<IObserver> _observers = new();

     public void AddObserver(IObserver observer)
     {
         Console.WriteLine("Add an observer to subject.");
         _observers.Add(observer);
     }

     public void RemoveObserver(IObserver observer)
     {
         _observers.Remove(observer);
         Console.WriteLine("Remove an observer from subject.");
     }

     public void Notify()
     {
         Console.WriteLine("Subject notifying observers...");

         foreach (var observer in _observers)
         {
            observer.Update();
         }
     }

     public void SetValue(int value)
     {
         Console.WriteLine($"The new state on the subject is {value}");
         Notify();
     }
}

public interface IObserver
{
    void Update();
}

internal class ObserverA : IObserver
{
    public void Update()
    {
        Console.WriteLine("ObserverA got notified.");
    }
}

internal class ObserverB : IObserver
{
    public void Update()
    {
        Console.WriteLine("ObserverB got notified.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        var subject = new Subject();
        var observerA = new ObserverA();
        subject.AddObserver(observerA);

        var observerB = new ObserverB();
        subject.AddObserver(observerB);

        subject.SetValue(5);
        subject.SetValue(9);

        subject.RemoveObserver(observerB);

        subject.SetValue(0);
    }
}
