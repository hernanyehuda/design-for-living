# תבנית Prototype

[למאמר המקורי בבלוג](https://hernan-yehuda.net/prototype/) · 2026-11-24

שנו סעיף בהצעה המשוכפלת ובדקו שהתבנית המקורית לא השתנתה.

### הרצה מקומית

מתוך תיקיית המאמר, עם ‎.NET 11 SDK‎

```sh
dotnet run --project demo
```

[קוד הדוגמה להרצה](demo/) · [אינדקס המאמרים](../../README.md)

## הקטעים לפי סדר הופעתם במאמר

הפרויקט להרצה מדגים חלק מהדוגמאות. הקטעים להלן כוללים גם שלבי ביניים, חלופות ולעיתים פלט או שגיאות מכוונות. אין להדביק את כולם יחד באותו קובץ.

### 01 · מסמך חדש, או עוד שם למסמך הקיים?

```csharp
public sealed class Section
{
    public string Heading { get; set; } = "";
    public string Text { get; set; } = "";
}

public sealed class Document
{
    public string Title { get; set; } = "";

    public List<Section> Sections { get; set; } = new();
}
```

### 02 · מסמך חדש, או עוד שם למסמך הקיים?

```csharp
var template = new Document
{
    Title = "Project proposal",
    Sections = new List<Section>
    {
        new Section
        {
            Heading = "Scope",
            Text = "Describe the project here."
        }
    }
};
```

### 03 · מסמך חדש, או עוד שם למסמך הקיים?

```csharp
var proposal = template;
proposal.Title = "Website proposal";

Console.WriteLine(template.Title);
```

### 04 · מסמך חדש, או עוד שם למסמך הקיים?

```text
Website proposal
```

### 05 · מסמך חדש, או עוד שם למסמך הקיים?

```csharp
public Document ShallowCopy()
{
    return (Document)MemberwiseClone();
}
```

### 06 · מסמך חדש, או עוד שם למסמך הקיים?

```csharp
var proposal = template.ShallowCopy();

proposal.Title = "Website proposal";

Console.WriteLine(template.Title);
// Project proposal

Console.WriteLine(
    ReferenceEquals(template, proposal));
// False
```

### 07 · מסמך חדש, או עוד שם למסמך הקיים?

```csharp
proposal.Sections[0].Text = "Build an online store.";

Console.WriteLine(template.Sections[0].Text);
// Build an online store.
```

### 08 · העתקנו את המסמך. מה עם מה שבתוכו?

```csharp
Console.WriteLine(
    ReferenceEquals(template.Sections, proposal.Sections));
// True
```

### 09 · העתקנו את המסמך. מה עם מה שבתוכו?

```csharp
public Document CopyWithNewList()
{
    var copy = (Document)MemberwiseClone();

    copy.Sections = new List<Section>(Sections);

    return copy;
}
```

### 10 · העתקנו את המסמך. מה עם מה שבתוכו?

```csharp
var proposal = template.CopyWithNewList();

Console.WriteLine(
    ReferenceEquals(template.Sections, proposal.Sections));
// False

Console.WriteLine(
    ReferenceEquals(
        template.Sections[0],
        proposal.Sections[0]));
// True
```

### 11 · כל אובייקט אחראי להעתיק את החלק שלו

```csharp
public interface IPrototype<T>
{
    T Clone();
}
```

### 12 · כל אובייקט אחראי להעתיק את החלק שלו

```csharp
public sealed class Section : IPrototype<Section>
{
    public string Heading { get; set; } = "";
    public string Text { get; set; } = "";

    public Section Clone()
    {
        return new Section
        {
            Heading = Heading,
            Text = Text
        };
    }
}

public sealed class Document : IPrototype<Document>
{
    public string Title { get; set; } = "";

    public List<Section> Sections { get; set; } = new();

    public Document Clone()
    {
        var copy = new Document
        {
            Title = Title
        };

        foreach (Section section in Sections)
        {
            copy.Sections.Add(section.Clone());
        }

        return copy;
    }
}
```

### 13 · כל אובייקט אחראי להעתיק את החלק שלו

```csharp
var proposal = template.Clone();

proposal.Title = "Website proposal";
proposal.Sections[0].Text = "Build an online store.";

proposal.Sections.Add(new Section
{
    Heading = "Delivery",
    Text = "Six weeks."
});

Console.WriteLine(template.Title);
// Project proposal

Console.WriteLine(template.Sections[0].Text);
// Describe the project here.

Console.WriteLine(template.Sections.Count);
// 1
```

### 14 · כל אובייקט אחראי להעתיק את החלק שלו

```csharp
public static T CreateCopy<T>(IPrototype<T> prototype)
{
    return prototype.Clone();
}
```

### 15 · ומה לגבי records?

```csharp
public sealed record DocumentRecord(
    string Title,
    List<Section> Sections);
```

### 16 · ומה לגבי records?

```csharp
var original = new DocumentRecord(
    "Project proposal",
    new List<Section>
    {
        new Section
        {
            Heading = "Scope",
            Text = "Describe the project here."
        }
    });

var copy = original with
{
    Title = "Website proposal"
};

copy.Sections[0].Text = "Build an online store.";

Console.WriteLine(original.Sections[0].Text);
// Build an online store.
```
