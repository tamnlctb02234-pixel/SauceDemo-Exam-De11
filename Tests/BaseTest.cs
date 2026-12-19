using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SauceDemo.Exam.De11.Config;

namespace SauceDemo.Exam.De11.Tests;

public abstract class BaseTest
{
    protected IWebDriver Driver = null!;
    protected TestSettings Settings = null!;

    [SetUp]
    public void BaseSetUp()
    {
        Settings = TestSettings.Load();
        var options = new ChromeOptions();

        if (Settings.Headless)
        {
            options.AddArgument("--headless=new");
        }

        options.AddArgument("--guest");
        options.AddArgument($"--window-size={Settings.WindowSize}");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        options.AddUserProfilePreference("credentials_enable_service", false);
        options.AddUserProfilePreference("profile.password_manager_enabled", false);
        options.AddUserProfilePreference("profile.password_manager_leak_detection", false);

        Driver = new ChromeDriver(options);
        TestContext.Progress.WriteLine($"[START] {TestContext.CurrentContext.Test.Name} | Headless={Settings.Headless}");
    }

    [TearDown]
    public void BaseTearDown()
    {
        var outcome = TestContext.CurrentContext.Result.Outcome.Status;
        TestContext.Progress.WriteLine($"[END]   {TestContext.CurrentContext.Test.Name} | Status={outcome}");

        if (outcome == TestStatus.Failed)
        {
            CaptureScreenshot("FAIL");
        }

        Driver?.Quit();
        Driver?.Dispose();
    }

    protected string CaptureScreenshot(string label)
    {
        if (Driver is not ITakesScreenshot takesScreenshot)
            return string.Empty;

        var projectRoot = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, "..", "..", ".."));
        var screenshotsDir = Path.Combine(projectRoot, "screenshots");
        Directory.CreateDirectory(screenshotsDir);

        var rawName = $"{TestContext.CurrentContext.Test.Name}_{label}_{DateTime.Now:yyyyMMdd_HHmmss}";
        var safeName = string.Concat(rawName.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
        var filePath = Path.Combine(screenshotsDir, $"{safeName}.png");

        takesScreenshot.GetScreenshot().SaveAsFile(filePath);
        TestContext.Progress.WriteLine($"[SCREENSHOT] Saved: {filePath}");
        return filePath;
    }
}