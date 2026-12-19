using NUnit.Framework;
using SauceDemo.Exam.De11.Pages;

namespace SauceDemo.Exam.De11.Tests;

[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class AI_Generated_BugDetectionDraft : BaseTest
{
    [Test]
    public void VerifyProductImages_FixedFromAIDraft()
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);

        loginPage.Open(Settings.BaseUrl);
        loginPage.Login("problem_user", "secret_sauce");
        Assert.That(inventoryPage.IsLoaded(), Is.True);

        var sources = inventoryPage.GetProductImageSources();
        Assert.That(sources.Count, Is.EqualTo(6));
        Assert.That(sources.Distinct().Count(), Is.EqualTo(1),
            "Phát hiện bug problem_user: 6 sản phẩm dùng chung 1 ảnh lỗi sl-404.");
    }
}