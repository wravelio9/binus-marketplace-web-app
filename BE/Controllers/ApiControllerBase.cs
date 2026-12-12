using System.Security.Claims;
using BE.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace BE.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    protected ObjectResult Error(int status, string message) => StatusCode(status, new MessageDto(message));

    /// <summary>Accepts only base64 data URLs of JPG/PNG up to maxBytes. Returns an error message or null.</summary>
    protected static string? ValidateImage(string dataUrl, int maxBytes)
    {
        string[] prefixes = ["data:image/jpeg;base64,", "data:image/png;base64,"];
        var prefix = prefixes.FirstOrDefault(p => dataUrl.StartsWith(p, StringComparison.OrdinalIgnoreCase));
        if (prefix is null) return "Format gambar harus JPG atau PNG";

        var bytes = new byte[dataUrl.Length];
        if (!Convert.TryFromBase64String(dataUrl[prefix.Length..], bytes, out var size)) return "Data gambar tidak valid";
        if (size > maxBytes) return $"Ukuran gambar maksimal {maxBytes / 1024 / 1024}MB";
        return null;
    }
}
