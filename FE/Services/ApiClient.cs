using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json;

namespace FE.Services;

public record ApiResult<T>(HttpStatusCode Status, T? Data, string? Error)
{
    public bool Ok => (int)Status is >= 200 and < 300;
}

/// <summary>Thrown when the API rejects the stored token; handled in Program.cs by signing out.</summary>
public class ApiUnauthorizedException : Exception;

/// <summary>The only way the WebClient gets data: HTTP calls to the Backend API.</summary>
public class ApiClient(HttpClient http, IHttpContextAccessor ctx)
{
    public const string TokenClaim = "token";

    public Task<ApiResult<T>> GetAsync<T>(string url) => SendAsync<T>(HttpMethod.Get, url);
    public Task<ApiResult<T>> PostAsync<T>(string url, object body) => SendAsync<T>(HttpMethod.Post, url, body);
    public Task<ApiResult<T>> PutAsync<T>(string url, object body) => SendAsync<T>(HttpMethod.Put, url, body);

    public async Task<ApiResult<T>> SendAsync<T>(HttpMethod method, string url, object? body = null)
    {
        using var req = new HttpRequestMessage(method, url);
        var token = ctx.HttpContext?.User.FindFirstValue(TokenClaim);
        if (token is not null) req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (body is not null) req.Content = JsonContent.Create(body);

        try
        {
            using var res = await http.SendAsync(req);
            if (res.StatusCode == HttpStatusCode.Unauthorized && token is not null) throw new ApiUnauthorizedException();
            if (!res.IsSuccessStatusCode) return new(res.StatusCode, default, await ReadErrorAsync(res));
            return new(res.StatusCode, await res.Content.ReadFromJsonAsync<T>(), null);
        }
        catch (TaskCanceledException)
        {
            return new(HttpStatusCode.GatewayTimeout, default, "Server tidak merespons, silakan coba lagi");
        }
        catch (HttpRequestException)
        {
            return new(HttpStatusCode.ServiceUnavailable, default, "Tidak dapat terhubung ke server, silakan coba lagi");
        }
    }

    // API errors are either { "message": "..." } or ASP.NET validation ProblemDetails { "errors": { field: [..] } }.
    private static async Task<string> ReadErrorAsync(HttpResponseMessage res)
    {
        var fallback = $"Terjadi kesalahan ({(int)res.StatusCode})";
        try
        {
            using var doc = JsonDocument.Parse(await res.Content.ReadAsStringAsync());
            var root = doc.RootElement;
            if (root.TryGetProperty("message", out var msg)) return msg.GetString() ?? fallback;
            if (root.TryGetProperty("errors", out var errors))
                foreach (var field in errors.EnumerateObject())
                    foreach (var e in field.Value.EnumerateArray())
                        return e.GetString() ?? fallback;
        }
        catch (JsonException) { }
        return fallback;
    }
}
