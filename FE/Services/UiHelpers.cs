using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FE.Services;

public static class UiHelpers
{
    private static readonly CultureInfo Id = CultureInfo.GetCultureInfo("id-ID");
    private static readonly string[] ImageExtensions = [".jpg", ".jpeg", ".png"];

    /// <summary>2500000 -> "IDR 2.500.000"</summary>
    public static string Idr(decimal amount) => "IDR " + amount.ToString("N0", Id);

    /// <summary>Shows a custom popup toast on the next rendered page.</summary>
    public static void Toast(this PageModel page, string message, bool error = false)
    {
        page.TempData["Toast"] = message;
        page.TempData["ToastType"] = error ? "error" : "success";
    }

    /// <summary>Validates uploaded photos (JPG/PNG, size, count); adds errors to ModelState under key.</summary>
    public static void ValidateImages(ModelStateDictionary state, string key, IReadOnlyCollection<IFormFile> files,
        int maxBytes, int minCount, int maxCount, int existing = 0)
    {
        var total = existing + files.Count;
        if (total < minCount || total > maxCount)
            state.AddModelError(key, minCount == maxCount ? $"Pilih {minCount} foto" : $"Jumlah foto minimal {minCount} dan maksimal {maxCount}");
        if (files.Any(f => !ImageExtensions.Contains(Path.GetExtension(f.FileName).ToLowerInvariant())))
            state.AddModelError(key, "Format foto hanya boleh JPG, JPEG, atau PNG");
        if (files.Any(f => f.Length > maxBytes))
            state.AddModelError(key, $"Ukuran foto maksimal {maxBytes / 1024 / 1024}MB");
    }

    public static async Task<string> ToDataUrlAsync(IFormFile file)
    {
        using var ms = new MemoryStream();
        await file.CopyToAsync(ms);
        var mime = Path.GetExtension(file.FileName).ToLowerInvariant() == ".png" ? "image/png" : "image/jpeg";
        return $"data:{mime};base64,{Convert.ToBase64String(ms.ToArray())}";
    }
}
