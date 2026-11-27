namespace DevOpsPortfolio.App;

public static class EnvironmentConfiguration
{
    public static string Resolve(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "development";
        }

        return value.Trim();
    }
}