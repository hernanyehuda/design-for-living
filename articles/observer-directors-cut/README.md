# Observer – גרסת הבמאי

[למאמר המקורי בבלוג](https://hernan-yehuda.net/observer-directors-cut/) · 2022-07-29

הסירו את ObserverB לפני העדכון האחרון ובדקו מי מקבל אותו. לדוגמה נוספה המחלקה החסרה לפי המימוש של ObserverA.

### הרצה מקומית

מתוך תיקיית המאמר, עם ‎.NET 11 SDK‎

```sh
dotnet run --project demo
```

[קוד הדוגמה להרצה](demo/) · [אינדקס המאמרים](../../README.md)

## הקטעים לפי סדר הופעתם במאמר

הפרויקט להרצה מדגים חלק מהדוגמאות. הקטעים להלן כוללים גם שלבי ביניים, חלופות ולעיתים פלט או שגיאות מכוונות. אין להדביק את כולם יחד באותו קובץ.

### 01

```csharp
public interface ISubject
{
   void AddObserver(IObserver observer);

   void RemoveObserver(IObserver observer);

   void Notify();
}
```

### 02

```csharp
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
```

### 03

```csharp
public interface IObserver
{
    void Update();
}
```

### 04

```csharp
internal class ObserverA : IObserver
{
    public void Update()
    {
        Console.WriteLine("ObserverA got notified.");
    }
}
```

### 05

```csharp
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
```

### 06 · דילמה

```csharp
public void Notify()
{
    Console.WriteLine("Subject notifying observers...");

    foreach (var observer in _observers)
    {
      observer.Update(newState);
    }
}
```

### 07 · דילמה

```csharp
public void Notify()
{
   Console.WriteLine("Subject notifying observers...");

    foreach (var observer in _observers)
    {
         observer.Update();
         //בלי ערכים שנשלחים
    }
   }
```

### 08 · דילמה

```csharp
internal class ObserverA : IObserver
{
    public void Update()
    {
       Subject subject = new Subject();
        var newValue = subject.GetNewValue();
    }
}
```
