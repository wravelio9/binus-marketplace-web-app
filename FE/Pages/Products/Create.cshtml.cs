using System.ComponentModel.DataAnnotations;
using System.Net;
using FE.Models;
using FE.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FE.Pages.Products;

[Authorize]
public class CreateModel(ApiClient api) : PageModel
{
    public const int MaxPhotos = 10;
    public const int MaxPhotoBytes = 5 * 1024 * 1024;

    [BindProperty]
    public ProductInput Input { get; set; } = new();

    [BindProperty]
    public List<IFormFile> Photos { get; set; } = [];

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        UiHelpers.ValidateImages(ModelState, nameof(Photos), Photos, MaxPhotoBytes, 1, MaxPhotos);
        if (!ModelState.IsValid) return Page();

        var images = new List<string>();
        foreach (var f in Photos) images.Add(await UiHelpers.ToDataUrlAsync(f));

        var res = await api.PostAsync<CreatedProduct>("api/v1/products", new
        {
            name = Input.Name.Trim(),
            price = decimal.Parse(Input.Price),
            description = Input.Description.Trim(),
            images,
        });
        if (!res.Ok)
        {
            this.Toast(res.Status is HttpStatusCode.ServiceUnavailable or HttpStatusCode.GatewayTimeout
                ? "Koneksi terputus saat mengunggah, silakan coba lagi"
                : res.Error!, error: true);
            return Page();
        }

        this.Toast("Listing berhasil dibuat");
        return RedirectToPage("/Products/Details", new { id = res.Data!.Id });
    }
}

/// <summary>Shared by Create and Edit product forms.</summary>
public class ProductInput
{
    [Required(ErrorMessage = "Item name wajib diisi"), StringLength(100, ErrorMessage = "Item name maksimal 100 karakter")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Price wajib diisi")]
    [RegularExpression("^[0-9]+$", ErrorMessage = "Price harus angka murni tanpa titik atau koma")]
    [Range(1, 1_000_000_000_000, ErrorMessage = "Price harus lebih besar dari 0")]
    public string Price { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description wajib diisi"), StringLength(2000, ErrorMessage = "Description maksimal 2000 karakter")]
    public string Description { get; set; } = string.Empty;
}
