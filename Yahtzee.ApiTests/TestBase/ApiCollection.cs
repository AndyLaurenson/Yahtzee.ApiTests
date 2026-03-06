using Xunit;

namespace Yahtzee.ApiTests.TestBase;

[CollectionDefinition("api")]
public sealed class ApiCollection : ICollectionFixture<TestFixture>
{
}