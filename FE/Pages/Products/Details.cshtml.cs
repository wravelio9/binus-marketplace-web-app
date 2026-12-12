using System.ComponentModel.DataAnnotations;
using FE.Models;
using FE.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FE.Pages.Products;

[Authorize]
public class DetailsModel(ApiClient api) : PageModel
{
    public ProductDetail Product { get; private set; } = null!;

    [BindProperty]
    [Required(ErrorMessage = "Komentar tidak boleh kosong")]
    [StringLength(500, ErrorMessage = "Komentar maksimal 500 karakter")]
    public string CommentText { get; set; } = string.Empty;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        ModelState.Clear(); // CommentText is only validated on post
        return await LoadAsync(id) ?? Page();
    }

    public async Task<IActionResult> OnPostCommentAsync(int id)
    {
        if (!ModelState.IsValid) return await LoadAsync(id) ?? Page();

        var res = await api.PostAsync<CommentItem>($"api/v1/products/{id}/comments", new { text = CommentText.Trim() });
        if (!res.Ok) this.Toast(res.Error!, error: true);
        return Redirect($"/Products/Details/{id}#comments");
    }

    public Task<IActionResult> OnPostSoldAsync(int id) =>
        OwnerActionAsync(HttpMethod.Patch, $"api/v1/products/{id}/sold", RedirectToPage(new { id }));

    public Task<IActionResult> OnPostDeleteAsync(int id) =>
        OwnerActionAsync(HttpMethod.Delete, $"api/v1/products/{id}", RedirectToPage("/Dashboard"));

    private async Task<IActionResult> OwnerActionAsync(HttpMethod method, string url, IActionResult onSuccess)
    {
        var res = await api.SendAsync<MessageDto>(method, url);
        this.Toast(res.Ok ? res.Data!.Message : res.Error!, error: !res.Ok);
        return res.Ok ? onSuccess : RedirectToPage();
    }

    /// <summary>Loads the product; returns a redirect when it can't be shown.</summary>
    private async Task<IActionResult?> LoadAsync(int id)
    {
        var res = await api.GetAsync<ProductDetail>($"api/v1/products/{id}");
        if (!res.Ok)
        {
            this.Toast(res.Error!, error: true);
            return RedirectToPage("/Dashboard");
        }
        Product = res.Data!;
        return null;
    }
}
