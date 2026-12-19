using NUnit.Framework;
using SauceDemo.Exam.De11.Pages;

namespace SauceDemo.Exam.De11.Tests;

[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class LegacyBugDetectionTests : BaseTest
{
    [Test]
    public void StandardUser_ProductImages_ShouldAllBeUnique()
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);

        loginPage.Open(Settings.BaseUrl);
        loginPage.Login("standard_user", "secret_sauce");
        Assert.That(inventoryPage.IsLoaded(), Is.True);

        var sources = inventoryPage.GetProductImageSources();
        TestContext.Progress.WriteLine($"[standard_user] Total images={sources.Count}, Unique={sources.Distinct().Count()}");

        Assert.That(sources.Count, Is.EqualTo(6));
        Assert.That(sources.Distinct().Count(), Is.EqualTo(6));
        Assert.That(sources.Any(s => s.Contains("sl-404", StringComparison.OrdinalIgnoreCase)), Is.False);
    }

    [Test]
    public void ProblemUser_ProductImages_ShouldDetectDuplicate404Bug()
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);

        loginPage.Open(Settings.BaseUrl);
        loginPage.Login("problem_user", "secret_sauce");
        Assert.That(inventoryPage.IsLoaded(), Is.True);

        var sources = inventoryPage.GetProductImageSources();
        TestContext.Progress.WriteLine($"[problem_user] Total images={sources.Count}, Unique={sources.Distinct().Count()}");

        Assert.That(sources.Count, Is.EqualTo(6));
        Assert.That(sources.All(s => s.Contains("sl-404", StringComparison.OrdinalIgnoreCase)), Is.True,
            "Kỳ vọng phát hiện tất cả 6 ảnh của problem_user bị lỗi trùng sl-404.");

        CaptureScreenshot("problem_user_duplicate_sl404");
    }

    [Test]
    public void StandardUser_CheckoutLastName_ShouldPersistAndProceed()
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);
        var cartPage = new CartPage(Driver, Settings.TimeoutSeconds);
        var checkoutPage = new CheckoutStepOnePage(Driver, Settings.TimeoutSeconds);

        loginPage.Open(Settings.BaseUrl);
        loginPage.Login("standard_user", "secret_sauce");
        inventoryPage.AddBackpackToCart();
        inventoryPage.GoToCart();
        Assert.That(cartPage.IsLoaded(), Is.True);

        cartPage.ProceedToCheckout();
        Assert.That(checkoutPage.IsLoaded(), Is.True);

        checkoutPage.FillCustomerInfo("Nguyen", "An", "700000");
        Assert.That(checkoutPage.GetLastNameValue(), Is.EqualTo("An"));

        checkoutPage.ClickContinue();
        Assert.That(checkoutPage.WaitMovedToStepTwo(), Is.True);
    }

    [Test]
    public void ProblemUser_CheckoutLastName_ShouldDetectBugNotPersisting()
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);
        var cartPage = new CartPage(Driver, Settings.TimeoutSeconds);
        var checkoutPage = new CheckoutStepOnePage(Driver, Settings.TimeoutSeconds);

        loginPage.Open(Settings.BaseUrl);
        loginPage.Login("problem_user", "secret_sauce");
        inventoryPage.AddBackpackToCart();
        inventoryPage.GoToCart();
        Assert.That(cartPage.IsLoaded(), Is.True);

        cartPage.ProceedToCheckout();
        Assert.That(checkoutPage.IsLoaded(), Is.True);

        checkoutPage.FillCustomerInfo("Nguyen", "An", "700000");
        var actualLastName = checkoutPage.GetLastNameValue();
        TestContext.Progress.WriteLine($"[problem_user] LastName value after typing='An' -> actual='{actualLastName}'");

        Assert.That(actualLastName, Is.Empty, "Bug thực tế trên problem_user: ô Last Name không giữ giá trị.");
        checkoutPage.ClickContinue();
        Assert.That(checkoutPage.GetErrorMessage(), Does.Contain("Last Name is required"));

        CaptureScreenshot("problem_user_lastname_bug");
    }
}