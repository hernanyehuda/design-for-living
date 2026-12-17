var documents = new Folder("Documents");

documents.Add(new FileItem("spec.pdf", 1_200));
documents.Add(new FileItem("notes.txt", 300));

var project = new Folder("Project");

project.Add(new FileItem("readme.txt", 100));
project.Add(documents);

Console.WriteLine(project.GetSize()); // 1600
static void PrintSize(IFileSystemItem item)
{
    Console.WriteLine(
        $"{item.Name}: {item.GetSize()} bytes");
}
PrintSize(new FileItem("logo.png", 800));
PrintSize(project);
void Check(bool value, string name) { if (!value) throw new Exception(name); Console.WriteLine("PASS: " + name); }
Check(project.GetSize() == 1600, "Nested folder total");
Check(new FileItem("logo.png", 800).GetSize() == 800, "File size");
Check(new Folder("Empty").GetSize() == 0, "Empty folder");
var root = new Folder("Root");
root.Add(project);
Check(root.GetSize() == 1600, "Additional nesting level");
documents.Add(new FileItem("more.txt", 400));
Check(root.GetSize() == 2000, "Recalculation after change");
bool negativeRejected = false;
try { new FileItem("bad", -1); } catch (ArgumentOutOfRangeException) { negativeRejected = true; }
Check(negativeRejected, "Negative size rejected");
bool nullRejected = false;
try { root.Add(null!); } catch (ArgumentNullException) { nullRejected = true; }
Check(nullRejected, "Null child rejected");
public interface IFileSystemItem
{
    string Name { get; }

    long GetSize();
}

public sealed class FileItem : IFileSystemItem
{
    private readonly long _sizeInBytes;

    public string Name { get; }

    public FileItem(string name, long sizeInBytes)
    {
        if (sizeInBytes < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(sizeInBytes));
        }

        Name = name;
        _sizeInBytes = sizeInBytes;
    }

    public long GetSize()
    {
        return _sizeInBytes;
    }
}

public sealed class Folder : IFileSystemItem
{
    private readonly List<IFileSystemItem> _children = new();

    public string Name { get; }

    public Folder(string name)
    {
        Name = name;
    }

    public void Add(IFileSystemItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        _children.Add(item);
    }

    public long GetSize()
    {
        long total = 0;

        foreach (var child in _children)
        {
            total += child.GetSize();
        }

        return total;
    }
}
