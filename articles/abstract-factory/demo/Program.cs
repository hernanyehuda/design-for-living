var publisher = new ReportPublisher(
    new AzureServicesFactory());

await publisher.PublishAsync(
    "monthly-report.csv",
    new byte[] { 1, 2, 3 });

public interface IFileStorage
{
    Task UploadAsync(string fileName, byte[] content);
}

public interface IMessageQueue
{
    Task SendAsync(string message);
}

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

public interface ICloudServicesFactory
{
    IFileStorage CreateFileStorage();
    IMessageQueue CreateMessageQueue();
}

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
