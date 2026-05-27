using MarkE2ETests.Fixtures;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace MarkE2ETests.Pages;

public class TasksPage
{
    private readonly IPage _page;
    private readonly ILocator _inputTaskName;
    private readonly ILocator _buttonNewTask;

    public IPage Page => _page;

    public TasksPage(IPage page)
    {
        _page = page;
        _inputTaskName = page.Locator("input[class*=\"InputNewTask\"]");
        _buttonNewTask = page.Locator("button[class*=\"ButtonNewTask\"]");
    }

    public async Task Go()
    {
        await _page.GotoAsync(Configuration.BaseUrl);
    }

    public async Task Create(TaskModel task)
    {
        await _inputTaskName.FillAsync(task.Name);
        await _buttonNewTask.ClickAsync();
    }

    public async Task ShouldHaveText(string taskName)
    {
        var target = _page.Locator($"p", new PageLocatorOptions { HasText = taskName });
        await Assertions.Expect(target).ToBeVisibleAsync();
    }

    public async Task AlertHaveText(string text)
    {
        var target = _page.Locator(".swal2-html-container");
        await Assertions.Expect(target).ToHaveTextAsync(text);
    }

    public async Task<string> GetNameValidationMessage()
    {
        return await _inputTaskName.EvaluateAsync<string>("el => (el as HTMLInputElement).validationMessage");
    }

    public async Task Toggle(string taskName)
    {
        var row = TaskRow(taskName);
        await Assertions.Expect(row).ToBeVisibleAsync();
        await row.Locator("[class*=\"listItemToggle\"]").ClickAsync();
    }

    public async Task ShouldBeDone(string taskName)
    {
        var text = _page.Locator($"p", new PageLocatorOptions { HasText = taskName });
        await Assertions.Expect(text).ToHaveCSSAsync("text-decoration-line", "line-through");
    }

    public async Task Remove(string taskName)
    {
        var row = TaskRow(taskName);
        await Assertions.Expect(row).ToBeVisibleAsync();
        await row.Locator("[class*=\"DeleteButton\"]").ClickAsync();
    }

    public async Task ShouldNotExist(string taskName)
    {
        var text = _page.Locator($"p", new PageLocatorOptions { HasText = taskName });
        await Assertions.Expect(text).ToHaveCountAsync(0);
    }

    private ILocator TaskRow(string taskName)
    {
        return _page.Locator($"xpath=//p[text()=\"{taskName}\"]/ancestor::*[contains(@class,\"listItem_\")]");
    }
}
