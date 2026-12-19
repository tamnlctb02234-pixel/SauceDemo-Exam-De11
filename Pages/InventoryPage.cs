using OpenQA.Selenium;

namespace SauceDemo.Exam.De11.Pages;

public class InventoryPage : BasePage
{
    private readonly By _inventoryImages = By.CssSelector("img.inventory_item_img");
    private readonly By _addBackpackButton = By.CssSelector("[data-test='add-to-cart-sauce-labs-backpack']");
    private readonly By _removeBackpackButton = By.CssSelector("[data-test='remove-sauce-labs-backpack']");
    private readonly By _cartBadge = By.CssSelector("[data-test='shopping-cart-badge']");
    private readonly By _cartLink = By.CssSelector("[data-test='shopping-cart-link']");

    public InventoryPage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    public bool IsLoaded() => WaitUrlContains("inventory.html");

    public IReadOnlyList<string> GetProductImageSources()
    {
        var images = WaitAllVisible(_inventoryImages);
        return images.Select(img => img.GetAttribute("src") ?? string.Empty).ToList();
    }

    public void AddBackpackToCart() => Click(_addBackpackButton);

    public void RemoveBackpackFromInventory() => Click(_removeBackpackButton);

    public void WaitCartBadgeVisible() => WaitVisible(_cartBadge);

    public void WaitCartBadgeGone() => WaitInvisible(_cartBadge);

    public int GetCartBadgeCount()
    {
        var badges = Driver.FindElements(_cartBadge);
        if (badges.Count == 0) return 0;
        return int.TryParse(badges[0].Text, out var count) ? count : 0;
    }

    public bool IsRemoveBackpackVisible()
    {
        var buttons = Driver.FindElements(_removeBackpackButton);
        return buttons.Count > 0 && buttons[0].Displayed;
    }

    public void GoToCart() => Click(_cartLink);
}