using FluentAssertions;
using System.Net;
using System.Reflection.Metadata.Ecma335;
using System.Text.Json;
using Xunit;
using Xunit.Abstractions;
using Yahtzee.ApiTests.Models;
using Yahtzee.ApiTests.TestBase;

namespace Yahtzee.ApiTests.Tests;

[Collection("api")]
public sealed class YahtzeeTests
{
    private readonly TestFixture _fx;
    private readonly ITestOutputHelper _output;

    public YahtzeeTests(TestFixture fx, ITestOutputHelper output)
    {
        _fx = fx;
        _output = output;
    }

    [Fact]
    public async Task Yahtzee_Winner()
    {
        var resp = await _fx.Client.GetAsync("dice");
        var dto = JsonSerializer.Deserialize<DiceResponse>(resp.Body);

        foreach (var die in dto.Data)
        {
            var setResp = await _fx.Client.SetDieAsync(die.Id, 5);
            resp.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        resp = await _fx.Client.GetAsync("isYahtzee");
        _output.WriteLine($"Status: {resp.StatusCode}");
        _output.WriteLine($"Body: {resp.Body}");
        resp.StatusCode.Should().Be(HttpStatusCode.OK);

        resp = await _fx.Client.GetAsync("dice");
        _output.WriteLine($"Status: {resp.StatusCode}");
        _output.WriteLine($"Body: {resp.Body}");
        resp.StatusCode.Should().Be(HttpStatusCode.OK);
    }


    [Fact]
    public async Task Get_dice_returns_200_and_five_dice()
    {
        var resp = await _fx.Client.GetAsync("dice");
        resp.StatusCode.Should().Be(HttpStatusCode.OK);

        var dto = JsonSerializer.Deserialize<DiceResponse>(resp.Body);

        dto.Status.Should().Be("success");
        dto.Data.Should().HaveCount(5);

        foreach (var die in dto.Data)
        {
            die.Value.Should().BeInRange(1, 6);
        }

        _output.WriteLine($"Status: {resp.StatusCode}");
        _output.WriteLine($"Body: {resp.Body}");
    }

    [Fact]
    [Trait("Category", "Negative")]
    public async Task Get_dice_with_id_returns_404()
    {
        var resp = await _fx.Client.GetAsync("dice/1");

        resp.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Get_Player_Name()
    {
        var resp = await _fx.Client.GetAsync("playerName");
        var dto = JsonSerializer.Deserialize<PlayerNameResponse>(resp.Body);

        dto.Status.Should().Be("success");
        dto.Data.Should().NotBeNullOrEmpty();

        _output.WriteLine($"Status: {resp.StatusCode}");
        _output.WriteLine($"Body: {resp.Body}");
    }

    [Fact]
    public async Task Set_Player_Name()
    {
        var resp = await _fx.Client.SetPlayerNameAsync("Andy");

        _output.WriteLine($"Status: {resp.StatusCode}");
        resp.StatusCode.Should().Be(HttpStatusCode.NoContent);
        _output.WriteLine($"Body: {resp.Body}");
    }

    [Fact]
    [Trait("Category", "Negative")]
    public async Task Set_Player_Name_Bad_Auth()
    {
        var resp = await _fx.Client.SetPlayerNameAsync("Andy", "test", "wrong");

        _output.WriteLine($"Status: {resp.StatusCode}");
        resp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        _output.WriteLine($"Body: {resp.Body}");
    }

    [Theory]
    [InlineData(5)]
    [InlineData(3)]
    [InlineData(2)]
    public async Task Roll_Die_x_Happy(int id)
    {
        var resp = await _fx.Client.PostAsync($"rollDie/{id}");
        var dto = JsonSerializer.Deserialize<RollResponse>(resp.Body);

        dto.Status.Should().Be("success");
        dto.Data.Id.Should().Be(id);
        dto.Data.Value.Should().BeInRange(1, 6);
        _output.WriteLine($"Status: {resp.StatusCode}");
        _output.WriteLine($"Body: {resp.Body}");
    }

    [Theory]
    [InlineData(-4)]
    [InlineData(0)]
    [InlineData(6)]
    public async Task Roll_Die_x_Negative(int id)
    {
        var resp = await _fx.Client.PostAsync($"rollDie/{id}");

        resp.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var dto = JsonSerializer.Deserialize<ErrorResponse>(resp.Body);

        dto.Should().NotBeNull();
        dto!.Status.Should().Be("failed");
        dto.Data.Should().Contain("Die ID must be an integer between 1 and 5");

        _output.WriteLine($"Status: {resp.StatusCode}");
        _output.WriteLine($"Body: {resp.Body}");
    }
}
