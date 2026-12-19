using System.Text.Json;
using NUnit.Framework;
using SauceDemo.Exam.De11.Config;
using SauceDemo.Exam.De11.Pages;

namespace SauceDemo.Exam.De11.Tests;

[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class DataDrivenBugDetectionTests : BaseTest
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static IEnumerable<BugDetectionCase> GetBugDetectionCases()
    {
        var jsonPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "bug_detection_cases.json");
        var json = File.ReadAllText(jsonPath);
        return JsonSerializer.Deserialize<List<BugDetectionCase>>(json, JsonOptions) ?? [];
    }

    [TestCaseSource(nameof(GetBugDetectionCases))]
    public void ExecuteBugDetectionScenario(BugDetectionCase testCase)
    {
        TestContext.Progress.WriteLine($"[CASE] {testCase.CaseName} | User={testCase.Username} | Scenario={testCase.ScenarioType}");

        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);

        loginPage.Open(Settings.BaseUrl);
        loginPage.Login(testCase.Username, testCase.Password);
        Assert.That(inventoryPage.IsLoaded(), Is.True);

        switch (testCase.ScenarioType)
        {
            case "InventoryImages":
                var sources = inventoryPage.GetProductImageSources();
                if (testCase.ExpectBug)
                {
                    Assert.That(sources.All(s => s.Contains("sl-404", StringComparison.OrdinalIgnoreCase)), Is.True);
                    CaptureScreenshot(testCase.CaseName);
                }
                else
                {
                    Assert.That(sources.Distinct().Count(), Is.EqualTo(6));
                }
                break;

            case "CartRemove":
                inventoryPage.AddBackpackToCart();
                inventoryPage.WaitCartBadgeVisible();
                Assert.That(inventoryPage.GetCartBadgeCount(), Is.EqualTo(1));

                inventoryPage.RemoveBackpackFromInventory();
                if (testCase.ExpectBug)
                {
                    Assert.That(inventoryPage.GetCartBadgeCount(), Is.EqualTo(1),
                        "Bug problem_user: bấm Remove ở trang Inventory không xóa được sản phẩm.");
                    Assert.That(inventoryPage.IsRemoveBackpackVisible(), Is.True);
                    CaptureScreenshot(testCase.CaseName);
                }
                else
                {
                    inventoryPage.WaitCartBadgeGone();
                    Assert.That(inventoryPage.GetCartBadgeCount(), Is.EqualTo(0));
                }
                break;

            case "CheckoutLastName":
                inventoryPage.AddBackpackToCart();
                inventoryPage.GoToCart();

                var cartPage = new CartPage(Driver, Settings.TimeoutSeconds);
                Assert.That(cartPage.IsLoaded(), Is.True);
                cartPage.ProceedToCheckout();

                var checkoutPage = new CheckoutStepOnePage(Driver, Settings.TimeoutSeconds);
                Assert.That(checkoutPage.IsLoaded(), Is.True);

                checkoutPage.FillCustomerInfo(testCase.FirstName, testCase.LastName, testCase.PostalCode);
                if (testCase.ExpectBug)
                {
                    Assert.That(checkoutPage.GetLastNameValue(), Is.Empty);
                    checkoutPage.ClickContinue();
                    Assert.That(checkoutPage.GetErrorMessage(), Does.Contain("Last Name is required"));
                    CaptureScreenshot(testCase.CaseName);
                }
                else
                {
                    Assert.That(checkoutPage.GetLastNameValue(), Is.EqualTo(testCase.LastName));
                    checkoutPage.ClickContinue();
                    Assert.That(checkoutPage.WaitMovedToStepTwo(), Is.True);
                }
                break;

            default:
                Assert.Fail($"ScenarioType không hợp lệ: {testCase.ScenarioType}");
                break;
        }
    }
}