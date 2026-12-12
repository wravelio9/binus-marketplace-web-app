using FE.Models;
using FE.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FE.Pages;

[Authorize]
public class DashboardModel(ApiClient api) : PageModel
{
    private const int PageSize = 4;

    public ListingSectionViewModel MyListingsSection { get; private set; } = new();
    public ListingSectionViewModel MarketplaceSection { get; private set; } = new();

    public async Task OnGetAsync()
    {
        MyListingsSection = await LoadAsync("mine", null, 1);
        MarketplaceSection = await LoadAsync("marketplace", null, 1);
    }

    /// <summary>AJAX: re-renders only one section's grid (search / pagination without a full page reload).</summary>
    /// <remarks>The page number is "p" because "page" is a reserved Razor Pages route value.</remarks>
    public async Task<IActionResult> OnGetItemsAsync(string section, string? search, int p = 1) =>
        Partial("_ListingGrid", await LoadAsync(section, search, p));

    private async Task<ListingSectionViewModel> LoadAsync(string section, string? search, int page)
    {
        var mine = section == "mine";
        var url = $"api/v1/products{(mine ? "/mine" : "")}?page={page}&pageSize={PageSize}&search={Uri.EscapeDataString(search?.Trim() ?? "")}";
        var res = await api.GetAsync<PagedResult<ProductCard>>(url);

        var vm = new ListingSectionViewModel
        {
            SectionId = mine ? "mine" : "marketplace",
            Title = mine ? "My Listings" : "Marketplace",
            SearchPlaceholder = mine ? "Search in My Listings..." : "Search items in Marketplace...",
            ShowCreateButton = mine,
            Error = res.Error,
        };
        if (res.Ok) vm.Result = res.Data!;
        return vm;
    }
}
