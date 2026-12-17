# לתכנן Rate Limiter מבוזר: מי סופר את הבקשות?

[למאמר המקורי בבלוג](https://hernan-yehuda.net/distributed-rate-limiter/) · 2026-10-25

דמו Token Bucket עם שעון מדומה. ההדגמה מקומית לדלי יחיד. מימוש מבוזר דורש עדכון אטומי של המצב המשותף.

### הרצה מקומית

מתוך תיקיית המאמר, עם ‎.NET 11 SDK‎

```sh
dotnet run --project demo
```

[קוד הדוגמה להרצה](demo/) · [אינדקס המאמרים](../../README.md)

## הקטעים לפי סדר הופעתם במאמר

הפרויקט להרצה מדגים חלק מהדוגמאות. הקטעים להלן כוללים גם שלבי ביניים, חלופות ולעיתים פלט או שגיאות מכוונות. אין להדביק את כולם יחד באותו קובץ.

### 01 · חלון קבוע: Fixed Window

```text
customer-42 | 12:00 | 100
customer-42 | 12:01 | 0
```

### 02 · לשמור פחות מידע: Sliding Window Counter

```text
Previous window count = 80
Current window count  = 20
Previous window weight = 45 / 60 = 0.75

Estimated count = 80 × 0.75 + 20 = 80
```

### 03 · לא צריך טיימר לכל לקוח

```text
elapsed = now - lastUpdated

tokens = min(
    capacity,
    tokens + elapsed × refillRate
)
```

### 04 · זו לא מכסה קשיחה בחלון נע

```text
Allowed requests ≤ capacity + refillRate × elapsed
```

### 05 · איפה ממקמים את המנגנון?

```text
rate-limit:customer-42:orders-api
```

### 06 · אסימון אחד, שתי בקשות

```text
Read current state
Calculate new state

MULTI
    Save tokens
    Save lastUpdated
EXEC
```

### 07 · אסימון אחד, שתי בקשות

```text
Read
→ Calculate refill
→ Check available tokens
→ Consume if allowed
→ Save
```

### 08 · מה מחזירים כשאין תקציב?

```text
HTTP/1.1 429 Too Many Requests
Retry-After: 1
```
