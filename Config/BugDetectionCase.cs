namespace SauceDemo.Exam.De11.Config;

public class BugDetectionCase
{
    public string CaseName { get; set; } = string.Empty;
    public string ScenarioType { get; set; } = string.Empty; // InventoryImages | CartRemove | CheckoutLastName
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool ExpectBug { get; set; }
    public string FirstName { get; set; } = "Nguyen";
    public string LastName { get; set; } = "An";
    public string PostalCode { get; set; } = "700000";

    public override string ToString() => CaseName;
}