using OpenQA.Selenium;

namespace SauceDemo.Exam.De11.Pages;

public class CheckoutStepOnePage : BasePage
{
    private readonly By _firstNameInput = By.CssSelector("[data-test='firstName']");
    private readonly By _lastNameInput = By.CssSelector("[data-test='lastName']");
    private readonly By _postalCodeInput = By.CssSelector("[data-test='postalCode']");
    private readonly By _continueButton = By.CssSelector("[data-test='continue']");
    private readonly By _errorBanner = By.CssSelector("[data-test='error']");

    public CheckoutStepOnePage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    public bool IsLoaded() => WaitUrlContains("checkout-step-one.html");

    public void FillCustomerInfo(string firstName, string lastName, string postalCode)
    {
        Type(_firstNameInput, firstName);
        Type(_lastNameInput, lastName);
        Type(_postalCodeInput, postalCode);
    }

    public string GetFirstNameValue() => GetInputValue(_firstNameInput);

    public string GetLastNameValue() => GetInputValue(_lastNameInput);

    public void ClickContinue() => Click(_continueButton);

    public string GetErrorMessage() => GetText(_errorBanner);

    public bool WaitMovedToStepTwo() => WaitUrlContains("checkout-step-two.html");
}