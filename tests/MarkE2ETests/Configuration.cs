namespace MarkE2ETests;

public static class Configuration
{
    public static string BaseUrl => Environment.GetEnvironmentVariable("BASE_URL") ?? "http://localhost:5002";
    public static string BaseApi => Environment.GetEnvironmentVariable("BASE_API") ?? "http://localhost:5001";
}
