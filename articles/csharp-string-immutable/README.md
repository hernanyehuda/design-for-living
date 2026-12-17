# למה string בשפת #C הוא Immutable?

[למאמר המקורי בבלוג](https://hernan-yehuda.net/csharp-string-immutable/) · 2026-09-16

השוו את תוצאות ReferenceEquals עבור מחרוזות קבועות, שרשור בזמן ריצה ו-Intern.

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
string a = "Hello";
string b = "Hello";

Console.WriteLine(ReferenceEquals(a, b));
```

### 02

```csharp
int a = 4;
int b = 4;

Console.WriteLine(ReferenceEquals(a, b)); // False
```

### 03 · אותה מילה, אותו אובייקט

```csharp
string suffix = "World";

string a = "Hello" + suffix;
string b = "Hello" + suffix;

Console.WriteLine(a == b);                // True
Console.WriteLine(ReferenceEquals(a, b)); // False
```

### 04 · אותה מילה, אותו אובייקט

```csharp
const string suffix = "World";

string a = "Hello" + suffix;
string b = "Hello" + suffix;

Console.WriteLine(ReferenceEquals(a, b)); // True
```

### 05 · אפשר לבקש Interning גם במפורש

```csharp
string first = new string(new[] { 'H', 'i' });
string second = new string(new[] { 'H', 'i' });

Console.WriteLine(ReferenceEquals(first, second)); // False

first = string.Intern(first);
second = string.Intern(second);

Console.WriteLine(ReferenceEquals(first, second)); // True
```

### 06 · מה היה קורה אם היה אפשר לשנות אותו?

```csharp
string a = "Hello";
string b = a;
```

### 07 · מה היה קורה אם היה אפשר לשנות אותו?

```csharp
b[0] = 'J'; // קוד היפותטי: הוא לא מתקמפל
```

### 08 · מה היה קורה אם היה אפשר לשנות אותו?

```csharp
string name = "Hello";
name = "Jello";
```

### 09 · זה חשוב גם בלי Interning

```csharp
var users = new Dictionary<string, User>();
users["hernan"] = user;
```

### 10 · ויש גם מחיר

```csharp
string result = "";

for (int i = 0; i < 10000; i++)
{
    result += i;
}
```

### 11 · ויש גם מחיר

```csharp
var builder = new StringBuilder();

for (int i = 0; i < 10000; i++)
{
    builder.Append(i);
}

string result = builder.ToString();
```
