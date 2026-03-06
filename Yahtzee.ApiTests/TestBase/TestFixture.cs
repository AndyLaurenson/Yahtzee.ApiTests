using System;
using Microsoft.Extensions.Configuration;
using Yahtzee.ApiTests.Config;
using Yahtzee.ApiTests.Http;


namespace Yahtzee.ApiTests.TestBase;

public sealed class TestFixture : IDisposable
{
    public TestSettings Settings { get; }
    public YahtzeeClient Client { get; }

    public TestFixture()
    {
        var config = new ConfigurationBuilder()
     .AddJsonFile("appsettings.json", optional: true)
     .AddEnvironmentVariables()
     .Build();

        Settings = new TestSettings
        {
            BaseUrl = config["BaseUrl"] ?? "http://localhost:8080"
        };

        Client = new YahtzeeClient(Settings.BaseUrl);
    }

    public void Dispose()
    {
        Client.Dispose();
    }
}