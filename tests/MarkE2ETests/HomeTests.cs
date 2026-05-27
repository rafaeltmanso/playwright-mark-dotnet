using Microsoft.Playwright.NUnit;

namespace MarkE2ETests;

[TestFixture]
public class HomeTests : PageTest
{
    [Test]
    public async Task HomePage_ShouldDisplayCorrectTitle()
    {
        await Page.GotoAsync(Configuration.BaseUrl);
        await Expect(Page).ToHaveTitleAsync("Gerencie suas tarefas com Mark L");
    }
}
