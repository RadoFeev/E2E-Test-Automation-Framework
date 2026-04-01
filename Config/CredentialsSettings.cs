namespace SeleniumAutomationFramework.Config;

public class CredentialsSettings
{
    public string ValidUsername { get; set; } = string.Empty;

    public string ValidPassword { get; set; } = string.Empty;

    public string InvalidUsername { get; set; } = string.Empty;

    public string InvalidPassword { get; set; } = string.Empty;

    public string LockedOutUsername { get; set; } = string.Empty;
}
