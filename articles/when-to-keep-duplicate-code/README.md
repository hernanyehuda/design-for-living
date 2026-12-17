# מתי כדאי להשאיר קוד כפול

[למאמר המקורי בבלוג](https://hernan-yehuda.net/when-to-keep-duplicate-code/) · 2026-12-10

בדיקות לחישובי הנחה. השוו בין התוצאות לפני ואחרי שינוי הכלל של הנחת יום ההולדת.

### הרצה מקומית

מתוך תיקיית המאמר, עם ‎.NET 11 SDK‎

```sh
dotnet run --project demo
```

[קוד הדוגמה להרצה](demo/) · [אינדקס המאמרים](../../README.md)

## הקטעים לפי סדר הופעתם במאמר

הפרויקט להרצה מדגים חלק מהדוגמאות. הקטעים להלן כוללים גם שלבי ביניים, חלופות ולעיתים פלט או שגיאות מכוונות. אין להדביק את כולם יחד באותו קובץ.

### 01 · שתי הנחות באותו שיעור

```csharp
public static class MemberDiscount
{
    public static decimal Calculate(decimal total)
    {
        return total * 0.10m;
    }
}

public static class BirthdayDiscount
{
    public static decimal Calculate(decimal total)
    {
        return total * 0.10m;
    }
}
```

### 02 · שתי הנחות באותו שיעור

```csharp
public static class DiscountCalculator
{
    public static decimal Calculate(decimal total)
    {
        return total * 0.10m;
    }
}
```

### 03 · שתי הנחות באותו שיעור

```csharp
decimal memberDiscount = DiscountCalculator.Calculate(total);
decimal birthdayDiscount = DiscountCalculator.Calculate(total);
```

### 04 · ההטבות מתחילות להשתנות

```csharp
public static decimal Calculate(decimal total, bool isBirthday)
{
    decimal discount = total * 0.10m;

    return isBirthday ? Math.Min(discount, 50m) : discount;
}
```

### 05 · חוזרים לשתי מחלקות

```csharp
public static class MemberDiscount
{
    public static decimal Calculate(decimal total)
    {
        return total * 0.10m;
    }
}

public static class BirthdayDiscount
{
    public static decimal Calculate(decimal total)
    {
        return Math.Min(total * 0.10m, 50m);
    }
}
```
