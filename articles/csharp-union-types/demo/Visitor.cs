namespace Classic;
public interface IVisitor<T>
{
    T Visit(Song song);
    T Visit(Ad ad);
}
public interface IItem
{
    T Accept<T>(IVisitor<T> visitor);
}
public record Song(string Title, string Artist, int Seconds) : IItem
{
    public T Accept<T>(IVisitor<T> visitor) => visitor.Visit(this);
}
public record Ad(string Client, TimeSpan Duration) : IItem
{
    public T Accept<T>(IVisitor<T> visitor) => visitor.Visit(this);
}
public class LabelVisitor : IVisitor<string>
{
    public string Visit(Song s) => $"{s.Artist} - {s.Title}";
    public string Visit(Ad a) => $"Advertisement: {a.Client}";
}
