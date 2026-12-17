var dir = Path.Combine(Path.GetTempPath(), "ProxyCheck-" + Guid.NewGuid());
Directory.CreateDirectory(dir);
void Check(bool ok, string name) { if (!ok) throw new Exception(name); Console.WriteLine("PASS: " + name); }
var path=Path.Combine(dir,"manual.txt");
var proxy=new DocumentProxy("Manual",path);
Check(proxy.Title=="Manual", "Title available without a file");
bool missing=false;
try { proxy.Read(); } catch(FileNotFoundException) { missing=true; }
Check(missing,"Manual proxy defers failure until Read");
File.WriteAllText(path,"First");
Check(proxy.Read()=="First","Manual proxy retries after failure");
File.WriteAllText(path,"Changed");
Check(proxy.Read()=="First","Manual proxy reuses loaded content");
IDocument separate=new DocumentProxy("Manual",path);
Check(separate.Read()=="Changed","Separate proxies load independently");
var lazyPath=Path.Combine(dir,"lazy.txt");
var lazy=new LazyDocumentProxy("Lazy",lazyPath);
Exception? first=null; Exception? second=null;
try { lazy.Read(); } catch(FileNotFoundException e) { first=e; }
File.WriteAllText(lazyPath,"Available now");
try { lazy.Read(); } catch(FileNotFoundException e) { second=e; }
Check(first is not null && ReferenceEquals(first,second),"Lazy caches creation exception");
var parallel=new LazyDocumentProxy("Parallel",path);
var original=Console.Out;
var output=new StringWriter();
Console.SetOut(TextWriter.Synchronized(output));
var values=new string[100];
Parallel.For(0,100,i=> values[i]=parallel.Read());
Console.SetOut(original);
Check(values.All(v=>v=="Changed") && output.ToString().Split("Loading:").Length-1==1,"Lazy loads once across concurrent reads");
Console.WriteLine("All 7 checks passed.");
File.Delete(path);
File.Delete(lazyPath);
Directory.Delete(dir);

public interface IDocument
{
    string Title { get; }
    string Read();
}
public sealed class TextDocument : IDocument
{
    private readonly string _content;
    public string Title { get; }
    public TextDocument(string title, string path)
    {
        Title = title;
        Console.WriteLine($"Loading: {title}");
        _content = File.ReadAllText(path);
    }
    public string Read() => _content;
}
public sealed class DocumentProxy : IDocument
{
    private readonly string _path;
    private TextDocument? _document;
    public string Title { get; }
    public DocumentProxy(string title, string path)
    {
        Title = title;
        _path = path;
    }
    public string Read()
    {
        if (_document is null)
            _document = new TextDocument(Title, _path);
        return _document.Read();
    }
}
public sealed class LazyDocumentProxy : IDocument
{
    private readonly Lazy<TextDocument> _document;
    public string Title { get; }
    public LazyDocumentProxy(string title, string path)
    {
        Title = title;
        _document = new Lazy<TextDocument>(() => new TextDocument(title, path));
    }
    public string Read() => _document.Value.Read();
}
