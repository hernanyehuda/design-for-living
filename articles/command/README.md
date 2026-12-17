# תבנית העיצוב Command – אפשר לקבל עוד חומוס?

[למאמר המקורי בבלוג](https://hernan-yehuda.net/command/) · 2026-12-14

הזמינו חומוס וצ׳יפס דרך תור פקודות, ואז נסו להחזיר את עוצמת הקול למצבה הקודם עם Undo.

### הרצה מקומית

מתוך תיקיית המאמר, עם ‎.NET 11 SDK‎

```sh
dotnet run --project demo
```

[קוד הדוגמה להרצה](demo/) · [אינדקס המאמרים](../../README.md)

## הקטעים לפי סדר הופעתם במאמר

הפרויקט להרצה מדגים חלק מהדוגמאות. הקטעים להלן כוללים גם שלבי ביניים, חלופות ולעיתים פלט או שגיאות מכוונות. אין להדביק את כולם יחד באותו קובץ.

### 01 · מה זאת אומרת להפוך פעולה לאובייקט?

```csharp
public class Kitchen
{
    public void PrepareHumus(string topping)
    {
        Console.WriteLine($"Preparing humus with {topping}");
    }

    public void PrepareChips()
    {
        Console.WriteLine("Preparing chips");
    }
}
```

### 02 · מה זאת אומרת להפוך פעולה לאובייקט?

```csharp
var kitchen = new Kitchen();

kitchen.PrepareHumus("Mushrooms");
kitchen.PrepareChips();
```

### 03 · מה זאת אומרת להפוך פעולה לאובייקט?

```csharp
public interface ICommand
{
    void Execute();
}
```

### 04 · מה זאת אומרת להפוך פעולה לאובייקט?

```csharp
public class HumusCommand : ICommand
{
    private readonly Kitchen _kitchen;
    private readonly string _topping;

    public HumusCommand(Kitchen kitchen, string topping)
    {
        _kitchen = kitchen;
        _topping = topping;
    }

    public void Execute()
    {
        _kitchen.PrepareHumus(_topping);
    }
}
```

### 05 · מה זאת אומרת להפוך פעולה לאובייקט?

```csharp
public class ChipsCommand : ICommand
{
    private readonly Kitchen _kitchen;

    public ChipsCommand(Kitchen kitchen)
    {
        _kitchen = kitchen;
    }

    public void Execute()
    {
        _kitchen.PrepareChips();
    }
}
```

### 06 · מה זאת אומרת להפוך פעולה לאובייקט?

```csharp
var kitchen = new Kitchen();

ICommand humus = new HumusCommand(kitchen, "Mushrooms");
ICommand chips = new ChipsCommand(kitchen);
```

### 07 · מה זאת אומרת להפוך פעולה לאובייקט?

```csharp
humus.Execute();
chips.Execute();
```

### 08 · המלצר

```csharp
public class Waiter
{
    private readonly Queue<ICommand> _orders = new();

    public void TakeOrder(ICommand order)
    {
        _orders.Enqueue(order);
    }

    public void SubmitNextOrder()
    {
        if (_orders.TryDequeue(out var order))
        {
            order.Execute();
        }
    }
}
```

### 09 · המלצר

```csharp
var kitchen = new Kitchen();
var waiter = new Waiter();

waiter.TakeOrder(new HumusCommand(kitchen, "Mushrooms"));
waiter.TakeOrder(new ChipsCommand(kitchen));
waiter.TakeOrder(new HumusCommand(kitchen, "Pine nuts"));

waiter.SubmitNextOrder();
waiter.SubmitNextOrder();
waiter.SubmitNextOrder();
```

### 10 · אפשר ארוחה עסקית?

```csharp
public class MacroCommand : ICommand
{
    private readonly List<ICommand> _commands = new();

    public void Add(ICommand command)
    {
        _commands.Add(command);
    }

    public void Execute()
    {
        foreach (var command in _commands)
        {
            command.Execute();
        }
    }
}
```

### 11 · אפשר ארוחה עסקית?

```csharp
var businessLunch = new MacroCommand();

businessLunch.Add(new HumusCommand(kitchen, "Mushrooms"));
businessLunch.Add(new ChipsCommand(kitchen));

waiter.TakeOrder(businessLunch);
```

### 12 · ואם התחרטתי?

```csharp
public class Channel
{
    public int Volume { get; set; }
}
```

### 13 · ואם התחרטתי?

```csharp
public interface IUndoableCommand : ICommand
{
    void Undo();
}
```

### 14 · ואם התחרטתי?

```csharp
public class ChangeVolumeCommand : IUndoableCommand
{
    private readonly Channel _channel;
    private readonly int _newVolume;
    private int _previousVolume;

    public ChangeVolumeCommand(Channel channel, int newVolume)
    {
        _channel = channel;
        _newVolume = newVolume;
    }

    public void Execute()
    {
        _previousVolume = _channel.Volume;
        _channel.Volume = _newVolume;
    }

    public void Undo()
    {
        _channel.Volume = _previousVolume;
    }
}
```

### 15 · ואם התחרטתי?

```csharp
public class CommandManager
{
    private readonly Stack<IUndoableCommand> _undo = new();
    private readonly Stack<IUndoableCommand> _redo = new();

    public void Execute(IUndoableCommand command)
    {
        command.Execute();
        _undo.Push(command);
        _redo.Clear();
    }

    public void Undo()
    {
        if (_undo.TryPop(out var command))
        {
            command.Undo();
            _redo.Push(command);
        }
    }

    public void Redo()
    {
        if (_redo.TryPop(out var command))
        {
            command.Execute();
            _undo.Push(command);
        }
    }
}
```

### 16 · ואם התחרטתי?

```csharp
var channel = new Channel { Volume = 50 };
var manager = new CommandManager();

manager.Execute(new ChangeVolumeCommand(channel, 80));
manager.Execute(new ChangeVolumeCommand(channel, 30));

Console.WriteLine(channel.Volume); // 30

manager.Undo();
Console.WriteLine(channel.Volume); // 80

manager.Undo();
Console.WriteLine(channel.Volume); // 50

manager.Redo();
Console.WriteLine(channel.Volume); // 80
```

### 17 · ומה עם Delegates?

```csharp
public class Waiter
{
    private readonly Queue<Action> _orders = new();

    public void TakeOrder(Action order)
    {
        _orders.Enqueue(order);
    }

    public void SubmitNextOrder()
    {
        if (_orders.TryDequeue(out var order))
        {
            order();
        }
    }
}
```

### 18 · ומה עם Delegates?

```csharp
var kitchen = new Kitchen();
var waiter = new Waiter();

waiter.TakeOrder(() => kitchen.PrepareHumus("Mushrooms"));
waiter.TakeOrder(kitchen.PrepareChips);

waiter.SubmitNextOrder();
waiter.SubmitNextOrder();
```

### 19 · ומה עם Delegates?

```csharp
public class UndoableCommand : IUndoableCommand
{
    private readonly Action _execute;
    private readonly Action _undo;

    public UndoableCommand(Action execute, Action undo)
    {
        _execute = execute;
        _undo = undo;
    }

    public void Execute() => _execute();

    public void Undo() => _undo();
}
```

### 20 · ומה עם Delegates?

```csharp
var channel = new Channel { Volume = 50 };
var manager = new CommandManager();

int previousVolume = 0;

var command = new UndoableCommand(
    () =>
    {
        previousVolume = channel.Volume;
        channel.Volume = 80;
    },
    () => channel.Volume = previousVolume
);

manager.Execute(command);

Console.WriteLine(channel.Volume); // 80

manager.Undo();

Console.WriteLine(channel.Volume); // 50
```

### 21 · החומוסיה מתרחבת

```csharp
Action order = () => kitchen.PrepareHumus("Mushrooms");
```

### 22 · החומוסיה מתרחבת

```csharp
public record PrepareHumusCommand(
    Guid OrderId,
    string Topping);
```

### 23 · החומוסיה מתרחבת

```csharp
var command = new PrepareHumusCommand(
    Guid.NewGuid(),
    "Mushrooms"
);

string json = JsonSerializer.Serialize(command);
```

### 24 · החומוסיה מתרחבת

```json
{
    "OrderId": "8ad4df27-767e-41fd-9299-c5ce556ca8da",
    "Topping": "Mushrooms"
}
```

### 25 · החומוסיה מתרחבת

```csharp
public class PrepareHumusCommandHandler
{
    private readonly Kitchen _kitchen;

    public PrepareHumusCommandHandler(Kitchen kitchen)
    {
        _kitchen = kitchen;
    }

    public void Handle(PrepareHumusCommand command)
    {
        _kitchen.PrepareHumus(command.Topping);
    }
}
```

### 26 · החומוסיה מתרחבת

```csharp
var command =
    JsonSerializer.Deserialize<PrepareHumusCommand>(json)
    ?? throw new InvalidOperationException("Invalid order");

var kitchen = new Kitchen();
var handler = new PrepareHumusCommandHandler(kitchen);

handler.Handle(command);
```
