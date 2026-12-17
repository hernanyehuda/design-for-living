# להכיר את OpenMeter: מאירוע שימוש ועד ליתרה של הלקוח

[למאמר המקורי בבלוג](https://hernan-yehuda.net/openmeter-architecture/) · 2026-11-08

הדגמה מקומית של קליטת אירוע פעמיים וחיוב אחד לפי המקור ומזהה האירוע. אין צורך בשרת OpenMeter.

### הרצה מקומית

מתוך תיקיית המאמר, עם ‎.NET 11 SDK‎

```sh
dotnet run --project demo
```

[קוד הדוגמה להרצה](demo/) · [אינדקס המאמרים](../../README.md)

## הקטעים לפי סדר הופעתם במאמר

הפרויקט להרצה מדגים חלק מהדוגמאות. הקטעים להלן כוללים גם שלבי ביניים, חלופות ולעיתים פלט או שגיאות מכוונות. אין להדביק את כולם יחד באותו קובץ.

### 01 · קודם מדווחים מה קרה

```json
{
  "specversion": "1.0",
  "id": "request-123:input",
  "source": "chat-service",
  "type": "app.usage",
  "subject": "customer-42",
  "time": "2026-11-08T10:15:00Z",
  "data": {
    "addon": "chat",
    "credit_type": "input_tokens",
    "amount": "2000"
  }
}
```

### 02 · קודם מדווחים מה קרה

```json
{
  "key": "usage",
  "name": "Application usage",
  "aggregation": "sum",
  "event_type": "app.usage",
  "value_property": "$.amount",
  "dimensions": {
    "addon": "$.addon",
    "credit_type": "$.credit_type"
  }
}
```

### 03 · לאן האירוע מגיע?

```text
Application
     |
     v
OpenMeter API
     |
     v
   Kafka
     |
     v
 Sink Worker
     |
     v
 ClickHouse
```

### 04 · איך ClickHouse עוזרת לספירה?

```text
אבי, קלט, 2000
דני, פלט, 500
אבי, קלט, 3000
```

### 05 · איך ClickHouse עוזרת לספירה?

```text
לקוח:      אבי, דני, אבי
סוג שימוש: קלט, פלט, קלט
כמות:      2000, 500, 3000
```

### 06 · איך ClickHouse עוזרת לספירה?

```text
10:15 → 2,000 טוקנים
10:16 → 3,500 טוקנים
10:17 → 1,200 טוקנים
```

### 07 · בדיקת יתרה אינה שריון יתרה

```csharp
var balance = await GetBalanceAsync(customerId);

if (balance >= requiredAmount)
{
    await ExecuteOperationAsync();
    await ReportUsageAsync(requiredAmount);
}
```

### 08 · איפה Docker נכנסת לתמונה?

```text
openmeter
openmeter-sink-worker
openmeter-balance-worker
openmeter-billing-worker
```
