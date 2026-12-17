# תבנית Abstract Factory

[למאמר המקורי בבלוג](https://hernan-yehuda.net/abstract-factory/) · 2026-11-17

פרסמו דוח באמצעות משפחה של שירותי אחסון ותור מדומים. אין חיבור לענן.

### הרצה מקומית

מתוך תיקיית המאמר, עם ‎.NET 11 SDK‎

```sh
dotnet run --project demo
```

[קוד הדוגמה להרצה](demo/) · [אינדקס המאמרים](../../README.md)

## הקטעים לפי סדר הופעתם במאמר

הפרויקט להרצה מדגים חלק מהדוגמאות. הקטעים להלן כוללים גם שלבי ביניים, חלופות ולעיתים פלט או שגיאות מכוונות. אין להדביק את כולם יחד באותו קובץ.

### 01 · שני שירותים, בחירה אחת

```csharp
public interface IFileStorage
{
    Task UploadAsync(string fileName, byte[] content);
}

public interface IMessageQueue
{
    Task SendAsync(string message);
}
```

### 02 · שני שירותים, בחירה אחת

```csharp
public sealed class AzureFileStorage : IFileStorage
{
    public Task UploadAsync(string fileName, byte[] content)
    {
        Console.WriteLine($"Azure: uploading {fileName}");
        return Task.CompletedTask;
    }
}

public sealed class AzureMessageQueue : IMessageQueue
{
    public Task SendAsync(string message)
    {
        Console.WriteLine($"Azure: sending {message}");
        return Task.CompletedTask;
    }
}

public sealed class AwsFileStorage : IFileStorage
{
    public Task UploadAsync(string fileName, byte[] content)
    {
        Console.WriteLine($"AWS: uploading {fileName}");
        return Task.CompletedTask;
    }
}

public sealed class AwsMessageQueue : IMessageQueue
{
    public Task SendAsync(string message)
    {
        Console.WriteLine($"AWS: sending {message}");
        return Task.CompletedTask;
    }
}
```

### 03 · המקום שבו אפשר להתבלבל

```csharp
IFileStorage storage = new AzureFileStorage();
IMessageQueue queue = new AwsMessageQueue();
```

### 04 · המקום שבו אפשר להתבלבל

```csharp
public interface ICloudServicesFactory
{
    IFileStorage CreateFileStorage();
    IMessageQueue CreateMessageQueue();
}
```

### 05 · המקום שבו אפשר להתבלבל

```csharp
public sealed class AzureServicesFactory
    : ICloudServicesFactory
{
    public IFileStorage CreateFileStorage()
        => new AzureFileStorage();

    public IMessageQueue CreateMessageQueue()
        => new AzureMessageQueue();
}

public sealed class AwsServicesFactory
    : ICloudServicesFactory
{
    public IFileStorage CreateFileStorage()
        => new AwsFileStorage();

    public IMessageQueue CreateMessageQueue()
        => new AwsMessageQueue();
}
```

### 06 · הקוד שמטפל בדוח

```csharp
public sealed class ReportPublisher
{
    private readonly IFileStorage _storage;
    private readonly IMessageQueue _queue;

    public ReportPublisher(ICloudServicesFactory factory)
    {
        _storage = factory.CreateFileStorage();
        _queue = factory.CreateMessageQueue();
    }

    public async Task PublishAsync(
        string fileName,
        byte[] content)
    {
        await _storage.UploadAsync(fileName, content);
        await _queue.SendAsync($"ReportReady:{fileName}");
    }
}
```

### 07 · הקוד שמטפל בדוח

```csharp
var publisher = new ReportPublisher(
    new AzureServicesFactory());

await publisher.PublishAsync(
    "monthly-report.csv",
    new byte[] { 1, 2, 3 });
```

### 08 · הקוד שמטפל בדוח

```csharp
var publisher = new ReportPublisher(
    new AwsServicesFactory());

await publisher.PublishAsync(
    "monthly-report.csv",
    new byte[] { 1, 2, 3 });
```

### 09 · מישהו בכל זאת צריך לבחור

```csharp
ICloudServicesFactory factory = provider switch
{
    "Azure" => new AzureServicesFactory(),
    "AWS" => new AwsServicesFactory(),
    _ => throw new ArgumentException(
        $"Unsupported provider: {provider}")
};

var publisher = new ReportPublisher(factory);
```

### 10 · ואולי מספיק להזריק את השירותים?

```csharp
public ReportPublisher(
    IFileStorage storage,
    IMessageQueue queue)
{
    _storage = storage;
    _queue = queue;
}
```

### 11 · המחיר של משפחה קבועה

```csharp
ISecretStore CreateSecretStore();
```
