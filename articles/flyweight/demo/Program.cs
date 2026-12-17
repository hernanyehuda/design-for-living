var factory = new TreeTypeFactory(name =>
{
    Console.WriteLine($"Loading texture: {name}");

    return name switch
    {
        "Oak" => new byte[] { 1, 2, 3 },
        "Pine" => new byte[] { 4, 5, 6, 7 },
        _ => throw new ArgumentException(
            $"Unknown tree type: {name}")
    };
});

var trees = new[]
{
    new Tree(10, 20, 1.0, factory.Get("Oak")),
    new Tree(80, 35, 1.5, factory.Get("Oak")),
    new Tree(40, 90, 0.8, factory.Get("Pine"))
};

foreach (var tree in trees)
{
    tree.Draw();
}

Console.WriteLine($"Tree objects: {trees.Length}");
Console.WriteLine($"Shared types: {factory.Count}");
TreeType first = factory.Get("Oak");
TreeType second = factory.Get("Oak");

Console.WriteLine(
    ReferenceEquals(first, second)); // True
void Check(bool ok, string name) { if (!ok) throw new Exception(name); Console.WriteLine("PASS: " + name); }
Check(ReferenceEquals(first, second), "Same type shares identity");
Check(!ReferenceEquals(first,factory.Get("Pine")), "Different types remain distinct");
Check(factory.Count==2 && trees.Length==3, "Three trees with two types");
int loads=0;
var counted = new TreeTypeFactory(_=>{ loads++; return new byte[]{1,2}; });
for(int i=0;i<10000;i++) counted.Get("Oak");
Check(loads==1 && counted.Count==1, "One load for repeated requests");
var capture = new StringWriter();
var original=Console.Out;
Console.SetOut(capture);
trees[0].Draw(); trees[1].Draw();
Console.SetOut(original);
Check(capture.ToString().Contains("(10, 20)") && capture.ToString().Contains("(80, 35)"), "Independent positions");
bool unknown=false;
try { factory.Get("Unknown"); } catch(ArgumentException){unknown=true;}
Check(unknown && factory.Count==2, "Unknown type does not change cache");
byte[] source = {1,2,3};
var isolated = new TreeType("Oak",source);
source[0]=99;
var field=typeof(TreeType).GetField("_texture",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!;
var stored=(byte[])field.GetValue(isolated)!;
Check(stored[0]==1 && !ReferenceEquals(stored,source), "Defensive texture copy");
public sealed class TreeType
{
    private readonly byte[] _texture;

    public string Name { get; }

    public TreeType(string name, byte[] texture)
    {
        ArgumentNullException.ThrowIfNull(texture);

        Name = name;
        _texture = (byte[])texture.Clone();
    }

    public void Draw(int x, int y, double scale)
    {
        Console.WriteLine(
            $"{Name} at ({x}, {y}), " +
            $"scale: {scale}, " +
            $"texture: {_texture.Length} bytes");
    }
}

public sealed class TreeTypeFactory
{
    private readonly Dictionary<string, TreeType> _types =
        new(StringComparer.Ordinal);

    private readonly Func<string, byte[]> _loadTexture;

    public int Count => _types.Count;

    public TreeTypeFactory(
        Func<string, byte[]> loadTexture)
    {
        ArgumentNullException.ThrowIfNull(loadTexture);

        _loadTexture = loadTexture;
    }

    public TreeType Get(string name)
    {
        if (_types.TryGetValue(name, out var existing))
        {
            return existing;
        }

        byte[] texture = _loadTexture(name);

        var created = new TreeType(name, texture);

        _types.Add(name, created);

        return created;
    }
}

public sealed class Tree
{
    private readonly TreeType _type;

    public int X { get; }
    public int Y { get; }
    public double Scale { get; }

    public Tree(
        int x,
        int y,
        double scale,
        TreeType type)
    {
        ArgumentNullException.ThrowIfNull(type);

        X = x;
        Y = y;
        Scale = scale;
        _type = type;
    }

    public void Draw()
    {
        _type.Draw(X, Y, Scale);
    }
}
