# Decorator

[למאמר המקורי בבלוג](https://hernan-yehuda.net/decorator/) · 2021-06-28

הוסיפו גרגירים למנת חומוס ובדקו כיצד משתנים התיאור והמחיר.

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
public abstract class Humus
{
   public string Description { get; set; }
   public abstract string GetDescriotion();
   public abstract double CalculateCost();
}

public class PrivateHumus : Humus
{
  public PrivateHumus()
  {
     Description = "Private Humus";
  }
  public override string GetDescriotion()
  {
      return Description;
  }

  public override double CalculateCost()
  {
     return 18.00;
 }
}

public class DualHumus : Humus
{
   public DualHumus()
   {
     Description = "Dual Humus";
   }
   public override string GetDescriotion()
   {
    return Description;
   }
   public override double CalculateCost()
   {
      return 30.00;
   }
}

public class FamilyHumus : Humus
{
   public FamilyHumus()
   {
      Description = "Family Humus";
   }
   public override string GetDescriotion()
   {
       return Description;
   }

   public override double CalculateCost()
   {
       return 45.00;
   }
}
```

### 02

```csharp
public abstract class HumusDecorator : Humus
```

### 03

```csharp
protected  Humus Humus;
```

### 04

```csharp
protected HumusDecorator(Humus humus)
{
   Humus = humus;
}
```

### 05

```csharp
public abstract class HumusDecorator : Humus
{
     protected  Humus Humus;
	 
     protected HumusDecorator(Humus humus)
     {
         Humus = humus;
     }

     public override string GetDescriotion()
     {
         return Humus.GetDescriotion();
     }

     public override double CalculateCost()
     {
         return Humus.CalculateCost();
     }
}
```

### 06

```csharp
 public class Granules : HumusDecorator
{
    public Granules(Humus humus) : base(humus)
    {
        Description = "Granules";
    }

    public override string GetDescriotion()
    {
       return string.Format("{0}, {1}", Humus.GetDescriotion(), Description);
    }

    public override double CalculateCost()
    {
        return Humus.CalculateCost() + 3.00;
    }
}

public class Tehina : HumusDecorator
{

    public Tehina(Humus humus)
        : base(humus)
    {
        Description = "Tehina";
    }

    public override string GetDescriotion()
    {
        return string.Format("{0}, {1}", Humus.GetDescriotion(), Description);
    }

    public override double CalculateCost()
    {
        return Humus.CalculateCost() + 2.00;
    }
}

public class Msabbaha : HumusDecorator
{
    public Msabbaha(Humus humus)
        : base(humus)
    {
        Description = "Msabbaha";
    }

    public override string GetDescriotion()
    {
        return string.Format("{0}, {1}", Humus.GetDescriotion(), Description);
    }

    public override double CalculateCost()
    {
        return Humus.CalculateCost() + 4.00;
    }

}
```

### 07

```csharp
Humus myHumus = new PrivateHumus();

myHumus = new Granules(myHumus);

Console.WriteLine(myHumus.GetDescriotion());

Console.WriteLine(myHumus.CalculateCost());
```

### 08

```csharp
public interface IDbHandler
{
   void HandelDb(string sql);
}

public sealed class SqlHandler : IDbHandler
{
   public void HandelDb(string sql)
   {
        //Do Some Work
    }
}
```

### 09

```csharp
public void Main()
{
    var db = new SqlHandler();
    DoSomething(db);
}

public void DoSomething(IDbHandler db)
{
    db.HandelDb("query");
}
```

### 10

```csharp
public class SqlDecorator : IDbHandler
{
    protected IDbHandler DbHandler { get; set; }
    public SqlDecorator(IDbHandler db)
    {
        DbHandler = db;
    }

    public void HandelDb(string sql)
    {
        Console.WriteLine(sql);
        DbHandler.HandelDb(sql);
    }
}
```

### 11

```csharp
public void Main()
{
    IDbHandler db = new SqlHandler();
    var decorator = new SqlDecorator(db);

    DoSomething(decorator);
}

public void DoSomething(IDbHandler db)
{
    db.HandelDb("query");
}
```
