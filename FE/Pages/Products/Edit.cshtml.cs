using FE.Models;
using FE.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FE.Pages.Products;

[Authorize]
public class EditModel(ApiClient api) : PageModel
{
    [BindProperty]
    public ProductInput Input { get; set; } = new();

    [BindProperty]
    public List<int> KeepImageIds { get; set; } = [];

    [BindProperty]
    public List<IFormFile> NewPhotos { get; set; } = [];

    public List<ProductImage> ExistingImages { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var product = await LoadOwnedAsync(id);
        if (product is null) return RedirectToPage("/Dashboard");

        Input = new ProductInput { Name = product.Name, Price = ((long)product.Price).ToString(), Description = product.Description };
        ExistingImages = product.Images;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var product = await LoadOwnedAsync(id);
        if (product is null) return RedirectToPage("/Dashboard");

        ExistingImages = product.Images.Where(i => KeepImageIds.Contains(i.Id)).ToList();
        UiHelpers.ValidateImages(ModelState, nameof(NewPhotos), NewPhotos, CreateModel.MaxPhotoBytes, 1, CreateModel.MaxPhotos, ExistingImages.Count);
        if (!ModelState.IsValid) return Page();

        var newImages = new List<string>();
        foreach (var f in NewPhotos) newImages.Add(await UiHelpers.ToDataUrlAsync(f));

        var res = await api.PutAsync<MessageDto>($"api/v1/products/{id}", new
        {
            name = Input.Name.Trim(),
            price = decimal.Parse(Input.Price),
            description = Input.Description.Trim(),
            keepImageIds = ExistingImages.Select(i => i.Id),
            newImages,
        });
        if (!res.Ok)
        {
            this.Toast(res.Error!, error: true);
            return Page();
        }

        this.Toast("Perubahan berhasil disimpan");
        return RedirectToPage("/Products/Details", new { id });
    }

    private async Task<ProductDetail?> LoadOwnedAsync(int id)
    {
        var res = await api.GetAsync<ProductDetail>($"api/v1/products/{id}");
        if (res.Ok && res.Data!.IsOwner) return res.Data;

        this.Toast(res.Ok ? "Anda tidak memiliki akses ke produk ini" : res.Error!, error: true);
        return null;
    }
}
