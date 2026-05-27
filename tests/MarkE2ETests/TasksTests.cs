using MarkE2ETests.Fixtures;
using MarkE2ETests.Helpers;
using MarkE2ETests.Pages;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace MarkE2ETests;

[TestFixture]
public class TasksTests : PageTest
{
    private TasksPage _tasksPage = null!;

    [SetUp]
    public void Setup()
    {
        _tasksPage = new TasksPage(Page);
    }

    [Test]
    public async Task ShouldCreateNewTask()
    {
        var task = TestData.Success;
        await ApiHelpers.DeleteTaskByName(task.Name);
        await _tasksPage.Go();
        await _tasksPage.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        await _tasksPage.Create(task);
        await _tasksPage.ShouldHaveText(task.Name);
    }

    [Test]
    public async Task ShouldShowErrorOnDuplicateTask()
    {
        var task = TestData.Duplicate;
        await ApiHelpers.DeleteTaskByName(task.Name);
        await ApiHelpers.PostTask(task);
        await _tasksPage.Go();
        await _tasksPage.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        await _tasksPage.Create(task);
        await _tasksPage.AlertHaveText("Task already exists!");
    }

    [Test]
    public async Task ShouldValidateRequiredField()
    {
        var task = TestData.Required;
        await _tasksPage.Go();
        await _tasksPage.Create(task);
        var validationMessage = await _tasksPage.GetNameValidationMessage();
        Assert.That(validationMessage, Is.Not.Empty);
    }

    [Test]
    public async Task ShouldCompleteTask()
    {
        var task = TestData.Update;
        await ApiHelpers.DeleteTaskByName(task.Name);
        await ApiHelpers.PostTask(task);
        await _tasksPage.Go();
        await _tasksPage.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        await _tasksPage.Page.WaitForSelectorAsync(".task-list", new() { State = WaitForSelectorState.Visible });
        await _tasksPage.ShouldHaveText(task.Name);
        await _tasksPage.Toggle(task.Name);
        await _tasksPage.ShouldBeDone(task.Name);
    }

    [Test]
    public async Task ShouldDeleteTask()
    {
        var task = TestData.Delete;
        await ApiHelpers.DeleteTaskByName(task.Name);
        await ApiHelpers.PostTask(task);
        await _tasksPage.Go();
        await _tasksPage.Page.WaitForSelectorAsync(
            $".task-list .listItem_:has-text(\"{task.Name}\")",
            new() { State = WaitForSelectorState.Visible, Timeout = 10000 }
        );
        await _tasksPage.ShouldHaveText(task.Name);
        await _tasksPage.Remove(task.Name);
        await _tasksPage.ShouldNotExist(task.Name);
    }
}
