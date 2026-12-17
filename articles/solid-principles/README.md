# עקרונות SOLID בתכנות מונחה עצמים

[למאמר המקורי בבלוג](https://hernan-yehuda.net/solid-principles/) · 2024-07-08

חשבו שטח של מלבן ושל מעגל דרך אותה מחלקת בסיס ונסו להוסיף צורה נוספת.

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
public class Invoice
{
    public void CalculateTotal() 
    {
        // Logic for calculating total amount
    }
}

public class InvoicePrinter
{
    public void Print(Invoice invoice)
    {
        // Logic for printing the invoice
    }
}
```

### 02

```csharp
public abstract class Shape
{
    public abstract double Area();
}

public class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }

    public override double Area()
    {
        return Width * Height;
    }
}

public class Circle : Shape
{
    public double Radius { get; set; }

    public override double Area()
    {
        return Math.PI * Radius * Radius;
    }
}
```

### 03

```csharp
public class Bird
{
    public virtual void Fly()
    {
        // Birds can fly
    }
}

public class Ostrich : Bird
{
    public override void Fly()
    {
        throw new InvalidOperationException("Ostriches can't fly");
    }
}
```

### 04

```csharp
public abstract class Bird
{
    public abstract void Move();
}

public class FlyingBird : Bird
{
    public override void Move()
    {
        Console.WriteLine("Flying");
    }
}

public class Ostrich : Bird
{
    public override void Move()
    {
        Console.WriteLine("Running");
    }
}
```

### 05

```csharp
public interface IPrinter
{
    void Print();
}

public interface IScanner
{
    void Scan();
}

public class MultiFunctionPrinter : IPrinter, IScanner
{
    public void Print()
    {
        // Print logic
    }

    public void Scan()
    {
        // Scan logic
    }
}

public class SimplePrinter : IPrinter
{
    public void Print()
    {
        // Print logic
    }
}
```

### 06

```csharp
public interface ILogger
{
    void Log(string message);
}

public class FileLogger : ILogger
{
    public void Log(string message)
    {
        // Log to file
    }
}

public class DatabaseLogger : ILogger
{
    public void Log(string message)
    {
        // Log to database
    }
}
```

### 07

```csharp
public class UserService
{
    private readonly ILogger _logger;

    public UserService(ILogger logger)
    {
        _logger = logger;
    }

    public void CreateUser(string username)
    {
        // Create user logic
        _logger.Log("User created");
    }
}
```
