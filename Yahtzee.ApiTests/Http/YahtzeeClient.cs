using System;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Yahtzee.ApiTests.Http;

public sealed class YahtzeeClient : IDisposable
{
    private readonly HttpClient _http;

    public YahtzeeClient(string baseUrl)
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/"),
            Timeout = TimeSpan.FromSeconds(15)
        };
    }
    private static void AddBasicAuth(HttpRequestMessage request, string username = "admin", string password = "snakeeyes")
    {
        var base64 = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{username}:{password}"));
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", base64);
    }

    public async Task<ApiResponse> GetAsync(string path)
    {
        using var resp = await _http.GetAsync(path);
        var body = await resp.Content.ReadAsStringAsync();
        return new ApiResponse(resp.StatusCode, body);
    }

    public async Task<ApiResponse> PostAsync(string path, CancellationToken ct = default)
    {
        using var resp = await _http.PostAsync(path, content: null, ct);
        var body = await resp.Content.ReadAsStringAsync(ct);
        return new ApiResponse(resp.StatusCode, body);
    }

    public async Task<ApiResponse> SetDieAsync(
     int id,
     int value,
     string? username = "admin",
     string? password = "snakeeyes")
    {
        var json = JsonSerializer.Serialize(new { id, value });

        // This builds a custom HTTP request object. Method PUT and URL "die" (relative to base URL). The body is the JSON we just created, with content type application/json.
        using var request = new HttpRequestMessage(HttpMethod.Put, "die");

        //The data I’m sending is JSON and make the body of the request contain the JSON string.
        request.Content = new StringContent(json, Encoding.UTF8, "application/json");

        // Only add auth if both provided
        if (username != null && password != null)
        {
            AddBasicAuth(request, username, password);
        }

        using var resp = await _http.SendAsync(request);
        var body = await resp.Content.ReadAsStringAsync();

        return new ApiResponse(resp.StatusCode, body);
    }

    public async Task<ApiResponse> SetPlayerNameAsync(
     string name,
     string? username = null,
     string? password = null)
    {
        var json = JsonSerializer.Serialize(new { name });

        using var request = new HttpRequestMessage(HttpMethod.Put, "playerName");
        request.Content = new StringContent(json, Encoding.UTF8, "application/json");

        // Add auth
        if (username == null && password == null)
        {
            AddBasicAuth(request); // default admin/snakeeyes
        }
        else if (username != null && password != null)
        {
            AddBasicAuth(request, username, password); // custom creds
        }

        using var resp = await _http.SendAsync(request);
        var body = await resp.Content.ReadAsStringAsync();

        return new ApiResponse(resp.StatusCode, body);
    }

    public void Dispose() => _http.Dispose();
}

public sealed record ApiResponse(HttpStatusCode StatusCode, string Body);