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

public interface IPrototype<T>
{
    T Clone();
}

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
