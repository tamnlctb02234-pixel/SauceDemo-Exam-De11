using OpenQA.Selenium;

namespace SauceDemo.Exam.De11.Pages;

public class CartPage : BasePage
{
    private readonly By _cartItems = By.CssSelector("[data-test='inventory-item']");
    private readonly By _checkoutButton = By.CssSelector("[data-test='checkout']");

    public CartPage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    public bool IsLoaded() => WaitUrlContains("cart.html");

    public int GetCartItemCount() => Driver.FindElements(_cartItems).Count;

    public void ProceedToCheckout() => Click(_checkoutButton);
}