using NUnit.Framework;
using SeleniumAutomationFramework.Config;

namespace SeleniumAutomationFramework.Utils;

[AttributeUsage(AttributeTargets.Method)]
public sealed class RetryOnFailureAttribute : RetryAttribute
{
    public RetryOnFailureAttribute() : base(ConfigurationManager.TestSettings.RetryCount)
    {
    }

    public RetryOnFailureAttribute(int maxRetries) : base(maxRetries)
    {
    }
}
