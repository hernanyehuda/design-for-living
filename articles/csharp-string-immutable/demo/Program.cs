{
    string a = "Hello";
    string b = "Hello";

    Console.WriteLine(ReferenceEquals(a, b));
}

{
    string suffix = "World";

    string a = "Hello" + suffix;
    string b = "Hello" + suffix;

    Console.WriteLine(a == b);                // True
    Console.WriteLine(ReferenceEquals(a, b)); // False
}

{
    const string suffix = "World";

    string a = "Hello" + suffix;
    string b = "Hello" + suffix;

    Console.WriteLine(ReferenceEquals(a, b)); // True
}

{
    string first = new string(new[] { 'H', 'i' });
    string second = new string(new[] { 'H', 'i' });

    Console.WriteLine(ReferenceEquals(first, second)); // False

    first = string.Intern(first);
    second = string.Intern(second);

    Console.WriteLine(ReferenceEquals(first, second)); // True
}
