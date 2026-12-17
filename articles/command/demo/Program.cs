var kitchen = new Kitchen();
var waiter = new Waiter();

waiter.TakeOrder(new HumusCommand(kitchen, "Mushrooms"));
waiter.TakeOrder(new ChipsCommand(kitchen));
waiter.TakeOrder(new HumusCommand(kitchen, "Pine nuts"));

waiter.SubmitNextOrder();
waiter.SubmitNextOrder();
waiter.SubmitNextOrder();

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

public interface ICommand
{
    void Execute();
}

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

public class Channel
{
    public int Volume { get; set; }
}

public interface IUndoableCommand : ICommand
{
    void Undo();
}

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
