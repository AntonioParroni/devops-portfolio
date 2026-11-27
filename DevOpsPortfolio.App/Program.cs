using DevOpsPortfolio.App;

var environment = EnvironmentConfiguration.Resolve(
    Environment.GetEnvironmentVariable("APP_ENV")
);

Console.WriteLine(
    $"DevOps Portfolio started in {environment} environment."
);