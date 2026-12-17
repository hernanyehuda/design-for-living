# Design for Living

דוגמאות קוד מהבלוג של [ארנן יהודה](https://hernan-yehuda.net/). בכל תיקייה יש קישור למאמר, דוגמה עצמאית להרצה וקטעי הקוד לפי סדר הקריאה.

## Quick start

Install the .NET 11 SDK, clone this repository and run a sample from the root.

```sh
git clone https://github.com/hernanyehuda/design-for-living.git
cd design-for-living
dotnet run --project articles/csharp-union-types/demo
```

Each demo runs locally. See the article folders for the corresponding snippets, experiments and limitations.

## מאמרים מהחדש לישן

- 2026-12-17 · [Hangfire או Durable Task Scheduler? על כמה דברים שפיתחתי ומיקרוסופט כבר פיתחה לפניי](articles/hangfire-vs-durable-task-scheduler/) · [בלוג](https://hernan-yehuda.net/hangfire-vs-durable-task-scheduler/)
- 2026-12-16 · [שירים, פרסומות ו-Union Types בשפת ‎C#‎](articles/csharp-union-types/) · [בלוג](https://hernan-yehuda.net/csharp-union-types/)
- 2026-12-14 · [תבנית העיצוב Command – אפשר לקבל עוד חומוס?](articles/command/) · [בלוג](https://hernan-yehuda.net/command/)
- 2026-12-13 · [לתכנן להרחבה בלי לממש את כל העתיד](articles/yagni-design-for-change/) · [בלוג](https://hernan-yehuda.net/yagni-design-for-change/)
- 2026-12-11 · [תבנית Chain of Responsibility](articles/chain-of-responsibility/) · [בלוג](https://hernan-yehuda.net/chain-of-responsibility/)
- 2026-12-10 · [מתי כדאי להשאיר קוד כפול](articles/when-to-keep-duplicate-code/) · [בלוג](https://hernan-yehuda.net/when-to-keep-duplicate-code/)
- 2026-12-09 · [תבנית Proxy](articles/proxy/) · [בלוג](https://hernan-yehuda.net/proxy/)
- 2026-12-08 · [תבנית Flyweight](articles/flyweight/) · [בלוג](https://hernan-yehuda.net/flyweight/)
- 2026-12-01 · [תבנית Facade](articles/facade/) · [בלוג](https://hernan-yehuda.net/facade/)
- 2026-11-30 · [תבנית Composite](articles/composite/) · [בלוג](https://hernan-yehuda.net/composite/)
- 2026-11-29 · [תבנית Bridge](articles/bridge/) · [בלוג](https://hernan-yehuda.net/bridge/)
- 2026-11-28 · [תבנית Adapter](articles/adapter/) · [בלוג](https://hernan-yehuda.net/adapter/)
- 2026-11-25 · [תבנית Singleton](articles/singleton/) · [בלוג](https://hernan-yehuda.net/singleton/)
- 2026-11-24 · [תבנית Prototype](articles/prototype/) · [בלוג](https://hernan-yehuda.net/prototype/)
- 2026-11-23 · [תבנית Builder](articles/builder/) · [בלוג](https://hernan-yehuda.net/builder/)
- 2026-11-19 · [מה חדש בשפת ‎C# 15‎?](articles/whats-new-csharp-15/) · [בלוג](https://hernan-yehuda.net/whats-new-csharp-15/)
- 2026-11-17 · [תבנית Abstract Factory](articles/abstract-factory/) · [בלוג](https://hernan-yehuda.net/abstract-factory/)
- 2026-11-16 · [תבנית Factory Method](articles/factory-method/) · [בלוג](https://hernan-yehuda.net/factory-method/)
- 2026-11-15 · [ניהול משימות ותזמון עם Hangfire](articles/hangfire-background-jobs/) · [בלוג](https://hernan-yehuda.net/hangfire-background-jobs/)
- 2026-11-08 · [להכיר את OpenMeter: מאירוע שימוש ועד ליתרה של הלקוח](articles/openmeter-architecture/) · [בלוג](https://hernan-yehuda.net/openmeter-architecture/)
- 2026-10-25 · [לתכנן Rate Limiter מבוזר: מי סופר את הבקשות?](articles/distributed-rate-limiter/) · [בלוג](https://hernan-yehuda.net/distributed-rate-limiter/)
- 2026-10-21 · [תבנית Repository: מה אנחנו באמת מפרידים מהקוד?](articles/repository-pattern/) · [בלוג](https://hernan-yehuda.net/repository-pattern/)
- 2026-10-18 · [הכסף ירד מחשבון אחד. מה עם החשבון השני? להכיר את Unit of Work](articles/unit-of-work-two-accounts/) · [בלוג](https://hernan-yehuda.net/unit-of-work-two-accounts/)
- 2026-10-14 · [להכיר את ABP דרך פעולה אחת: ביטול הזמנה](articles/abp-cancel-order/) · [בלוג](https://hernan-yehuda.net/abp-cancel-order/)
- 2026-09-23 · [ההזמנה נשמרה, התשלום נתקע: איך מטפלים בתהליך שחוצה כמה מיקרוסרוויסים?](articles/order-saved-payment-stuck/) · [בלוג](https://hernan-yehuda.net/order-saved-payment-stuck/)
- 2026-09-16 · [למה string בשפת #C הוא Immutable?](articles/csharp-string-immutable/) · [בלוג](https://hernan-yehuda.net/csharp-string-immutable/)
- 2026-09-16 · [תבנית Strategy בשפת #C: האם באמת צריך מחלקה לכל דבר?](articles/strategy-pattern-csharp/) · [בלוג](https://hernan-yehuda.net/strategy-pattern-csharp/)
- 2024-07-08 · [עקרונות SOLID בתכנות מונחה עצמים](articles/solid-principles/) · [בלוג](https://hernan-yehuda.net/solid-principles/)
- 2022-07-29 · [Observer – גרסת הבמאי](articles/observer-directors-cut/) · [בלוג](https://hernan-yehuda.net/observer-directors-cut/)
- 2021-07-13 · [איך עובד Linq ב- #C](articles/how-linq-works-csharp/) · [בלוג](https://hernan-yehuda.net/how-linq-works-csharp/)
- 2021-07-08 · [Memento](articles/memento/) · [בלוג](https://hernan-yehuda.net/memento/)
- 2021-07-05 · [Inversion of Control ו Dependency Injection](articles/ioc-and-dependency-injection/) · [בלוג](https://hernan-yehuda.net/ioc-and-dependency-injection/)
- 2021-06-28 · [Decorator](articles/decorator/) · [בלוג](https://hernan-yehuda.net/decorator/)
- 2021-06-28 · [CLEAN CODE  – כתיבת קוד שגם בני אדם יכולים לקרוא](articles/clean-code/) · [בלוג](https://hernan-yehuda.net/clean-code/)
