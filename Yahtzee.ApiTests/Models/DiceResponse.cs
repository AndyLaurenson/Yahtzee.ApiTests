namespace Yahtzee.ApiTests.Models;

using System.Text.Json.Serialization;

public sealed class DiceResponse
{
    [JsonPropertyName("status")]
    public string Status { get; set; } = "";

    [JsonPropertyName("data")]
    public List<Die> Data { get; set; } = new();
}
public class PlayerNameResponse
{
    [JsonPropertyName("status")]
    public string Status { get; set; }
    [JsonPropertyName("data")]

    public string Data { get; set; }
}

public sealed class Die
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("value")]
    public int Value { get; set; }
}

public sealed class RollResponse
{
    [JsonPropertyName("status")]
    public string Status { get; set; } = "";

    [JsonPropertyName("data")]
    public Die Data { get; set; } = new();
}

public sealed class ErrorResponse
{
    [JsonPropertyName("status")]
    public string Status { get; set; } = "";

    [JsonPropertyName("data")]
    public string Data { get; set; } = "";
}