# Inversion of Control ו Dependency Injection

[למאמר המקורי בבלוג](https://hernan-yehuda.net/ioc-and-dependency-injection/) · 2021-07-05

החליפו את CreditCard ב-Cash. בגרסה להרצה נרשם מימוש אחד בכל פעם כי ה-Resolver משתמש ב-Dictionary.Add.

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
ITender tender = new CreditCard();
Till till = new Till(tender);
    public class Till
    {
        private readonly ITender _tender;
    
        public Till(ITender tender)
        {
        _tender = tender;
        }
    }
```

### 02

```csharp
ITender tender = new CreditCard();
Till till = new Till();
till.Tender = tender;
    public class Till
    {
      public ITender Tender { get; set; }
    }
```

### 03

```csharp
class Program
{
    static void Main(string[] args)
    {
        ITender tender = new CreditCard();
        Till till = new Till(tender);
    }
}
  
public class Till
{
    private readonly ITender _tender;
  
    public Till(ITender tender)
    {
        _tender = tender;
    }
}
  
public class CreditCard : ITender
{
}
  
public interface ITender
{
}
```

### 04

```csharp
public class Till
{
    private readonly ITender _tender;
  
    public Till(ITender tender)
    {
        _tender = tender;
    }
  
    public string Charge()
    {
        return _tender.Charge();
    }
}
  
public class CreditCard : ITender
{
    public string Charge()
    {
        return "CreditCard";
    }
}
public class Cash : ITender
{
    public string Charge()
    {
        return "Cash";
    }
}
  
public interface ITender
{
    string Charge();
}
```

### 05

```csharp
public class Resolver
{
    public ITender ResolveTender()
    {
        if (DateTime.Now.Second % 2 == 0)
        {
            return new CreditCard();
        }
        else
        {
            return new Cash();
        }
    }
}
```

### 06

```csharp
Resolver resolver = new Resolver();
Till till = new Till(resolver.ResolveTender());
var message = till.Charge();
Console.WriteLine(message);
```

### 07

```csharp
Till till = new Till(resolver.ResolveTender());
```

### 08

```csharp
Till till = resolver.Resolve<Till>();
```

### 09

```csharp
private Dictionary<Type,Type> _map = new Dictionary<Type, Type>();
```

### 10

```csharp
Type resolvedType = null;
try
{
    resolvedType = _map[typeToResolve];
}
catch (Exception)
{
    throw new Exception(string.Format("Could not find {0}", typeToResolve.FullName));
}
```

### 11

```csharp
Activator.CreateInstance(resolvedType);
```

### 12

```csharp
IList<object> parameters = new List<object>();
foreach (var constructorParameter in constructorParameters)
{
    parameters.Add(Resolve(constructorParameter.ParameterType));
}
```

### 13

```csharp
return firstConstructor.Invoke(parameters.ToArray());
```

### 14

```csharp
public void Register<TFrom, TTo>()
{
    _map.Add(typeof(TFrom), typeof(TTo));
}
```

### 15

```csharp
resolver.Register<Till, Till>();
resolver.Register<ITender, Cash>()
```

### 16

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
  
namespace ConsoleApplication5
{
    class Program
    {
        static void Main()
        {
          var resolver = new Resolver();
            resolver.Register<Till, Till>();
            resolver.Register<ITender, Cash>();
            resolver.Register<ITender, CreditCard>();
            var till = resolver.Resolve<Till>();
            var message = till.Charge();
            Console.WriteLine(message);
            Console.Read();
  
        }
    }
  
    public class Resolver
    {
      private Dictionary<Type, Type> _map = new Dictionary<Type, Type>();
        public T Resolve<T>()
        {
            return (T)Resolve(typeof(T));
        }
  
        private object Resolve(Type typeToResolve)
        {
            Type resolvedType;
            try
            {
                resolvedType = _map[typeToResolve];
            }
            catch (Exception)
            {
                throw new Exception(string.Format("Could not find {0}", typeToResolve.FullName));
            }
            var firstConstructor = resolvedType.GetConstructors().First();
            var constructorParameters = firstConstructor.GetParameters();
            if (!constructorParameters.Any())
            {
                return Activator.CreateInstance(resolvedType);
            }
  
            IList<object> parameters = constructorParameters.Select(constructorParameter => Resolve(constructorParameter.ParameterType)).ToList();
            return firstConstructor.Invoke(parameters.ToArray());
        }
  
        public void Register<TFrom, TTo>()
        {
            _map.Add(typeof(TFrom), typeof(TTo));
        }
    }
  
    public class Till
    {
        private readonly ITender _tender;
  
        public Till(ITender tender)
        {
            _tender = tender;
        }
  
        public string Charge()
        {
            return _tender.Charge();
        }
    }
  
    public class CreditCard : ITender
    {
        public string Charge()
        {
            return "CreditCard";
        }
    }
    public class Cash : ITender
    {
        public string Charge()
        {
            return "Cash";
        }
    }
  
    public interface ITender
    {
        string Charge();
    }
}
```
