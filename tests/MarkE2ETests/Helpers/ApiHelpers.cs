using System.Text;
using System.Text.Json;
using MarkE2ETests.Fixtures;

namespace MarkE2ETests.Helpers;

public static class ApiHelpers
{
    private static readonly HttpClient _client = new();

    public static async Task DeleteAllTasks()
    {
        var response = await _client.DeleteAsync($"{Configuration.BaseApi}/helper/tasks");
        response.EnsureSuccessStatusCode();
    }

    public static async Task DeleteTaskByName(string taskName)
    {
        var encoded = Uri.EscapeDataString(taskName);
        var response = await _client.DeleteAsync($"{Configuration.BaseApi}/helper/tasks/{encoded}");
        response.EnsureSuccessStatusCode();
    }

    public static async Task PostTask(TaskModel task)
    {
        var json = JsonSerializer.Serialize(new { name = task.Name });
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        var response = await _client.PostAsync($"{Configuration.BaseApi}/tasks", content);
        response.EnsureSuccessStatusCode();
    }
}
