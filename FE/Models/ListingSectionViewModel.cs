namespace FE.Models;

public class ListingSectionViewModel
{
    public string SectionId { get; set; } = string.Empty; // "mine" or "marketplace"
    public string Title { get; set; } = string.Empty;
    public string SearchPlaceholder { get; set; } = "Search...";
    public bool ShowCreateButton { get; set; }
    public PagedResult<ProductCard> Result { get; set; } = new([], 1, 4, 0, 1);
    public string? Error { get; set; }
}
