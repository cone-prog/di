namespace TagsCloudClient;

public record Setting(string Name,
    Func<object> GetValue,
    Action<string> SetValue);