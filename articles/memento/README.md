# Memento

[למאמר המקורי בבלוג](https://hernan-yehuda.net/memento/) · 2021-07-08

שחזרו את מצבי העורך בסדר הפוך בעזרת מחסנית.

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
 var editor = new Editor(); 

editor.Content = "a"; 
editor.Content = "b"; 
editor.Content = "c";
```

### 02

```csharp
editor.undo();
```

### 03

```csharp
class Originator
    {
        public string Content { get; set; }

        public Memento CreateState()
        {
            return new Memento(Content);
        }

        public void Restore(Memento state)
        {
            Content = state.Content;
        }

        public string GetContent()
        {
            return Content;
        }
    }
```

### 04

```csharp
public class Memento
    {
        public readonly string Content;

        public Memento(string content)
        {
            Content = content;
        }


    }
```

### 05

```csharp
 class Caretaker
    {
        private List<Memento> mementoes = new List<Memento>();

        public void Push(Memento state)
        {
            mementoes.Add(state);
        }

        public Memento Pop()
        {
            var lastIndex = mementoes.Count - 1;
            var lastState = mementoes[lastIndex];
            mementoes.Remove(lastState);
            return lastState;
        }
    }
```

### 06

```csharp
class Program
    {
        static void Main(string[] args)
        {
            var editor = new Originator();
            var history = new Caretaker();

            editor.Content = "a";
            history.Push(editor.CreateState());
          
            editor.Content = "b";
            history.Push(editor.CreateState());
            
            editor.Content = "c";
            editor.Restore(history.Pop());

            Console.WriteLine(editor.Content);
        }
    }
```
