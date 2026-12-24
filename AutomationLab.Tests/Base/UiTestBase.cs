using AutomationLab.Tests.Helpers;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace AutomationLab.Tests.Base;

public abstract class UiTestBase : PageTest
{
    [SetUp]
    public async Task BaseSetUpAsync()
    {
        
        await Page.GotoAsync(TestConfig.UiBaseUrl);
        await Context.Tracing.StartAsync(new TracingStartOptions
        {
            Screenshots = true,
            Snapshots = true,
            Sources = true
        });
    }

    public override BrowserNewContextOptions ContextOptions()
{
    return new BrowserNewContextOptions
    {
        ViewportSize = new ViewportSize { Width = 1920, Height = 1080 }
    };
}

    [TearDown]
    public async Task BaseTearDownAsync()
    {
        TestContext context = TestContext.CurrentContext;
        if (context.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed)
        {
            string screenshotPath = $"Screenshots/{context.Test.Name}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
            await Page.ScreenshotAsync(new PageScreenshotOptions { Path = screenshotPath });
            TestContext.AddTestAttachment(screenshotPath, "Screenshot on failure");
        }
        await Context.Tracing.StopAsync(new TracingStopOptions
        {
            Path = $"Traces/{context.Test.Name}_{DateTime.Now:yyyyMMdd_HHmmss}.zip"
        });
    }
}