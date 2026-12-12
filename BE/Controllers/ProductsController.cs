using BE.Data;
using BE.Dtos;
using BE.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BE.Controllers;

[Authorize]
[Route("api/v1/products")]
public class ProductsController(AppDbContext db) : ApiControllerBase
{
    private const int MaxResults = 30;
    private const int MaxImages = 10;
    private const int MaxImageBytes = 5 * 1024 * 1024;

    /// <summary>Marketplace: unsold products from other sellers.</summary>
    [HttpGet]
    public Task<PagedResult<ProductCardDto>> Marketplace(string? search, int page = 1, int pageSize = 4)
    {
        var me = CurrentUserId;
        return Paged(db.Products.Where(p => !p.IsSold && p.SellerId != me), search, page, pageSize);
    }

    /// <summary>My Listings: all products of the current user, sold ones included.</summary>
    [HttpGet("mine")]
    public Task<PagedResult<ProductCardDto>> Mine(string? search, int page = 1, int pageSize = 4)
    {
        var me = CurrentUserId;
        return Paged(db.Products.Where(p => p.SellerId == me), search, page, pageSize);
    }

    private static async Task<PagedResult<ProductCardDto>> Paged(IQueryable<Product> q, string? search, int page, int pageSize)
    {
        if (!string.IsNullOrWhiteSpace(search)) q = q.Where(p => p.Name.Contains(search.Trim()));
        pageSize = Math.Clamp(pageSize, 1, MaxResults);

        // At most the top 30 results are paged through.
        var total = Math.Min(await q.CountAsync(), MaxResults);
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        page = Math.Clamp(page, 1, totalPages);
        var take = Math.Min(pageSize, total - (page - 1) * pageSize);

        var items = take <= 0 ? [] : await q
            .OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id)
            .Skip((page - 1) * pageSize).Take(take)
            .Select(p => new ProductCardDto(p.Id, p.Name, p.Price,
                p.Images.OrderBy(i => i.SortOrder).Select(i => i.Data).FirstOrDefault(), p.IsSold))
            .ToListAsync();

        return new PagedResult<ProductCardDto>(items, page, pageSize, total, totalPages);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Detail(int id)
    {
        var me = CurrentUserId;
        var p = await db.Products
            .Include(x => x.Seller)
            .Include(x => x.Images)
            .Include(x => x.Comments).ThenInclude(c => c.User)
            .AsSplitQuery()
            .FirstOrDefaultAsync(x => x.Id == id);
        // Sold products are hidden from buyers.
        if (p is null || (p.IsSold && p.SellerId != me)) return Error(404, "Produk tidak ditemukan");

        return Ok(new ProductDetailDto(p.Id, p.Name, p.Price, p.Description, p.IsSold, p.SellerId == me,
            new SellerDto(p.Seller.Id, $"{p.Seller.FirstName} {p.Seller.LastName}".Trim(), p.Seller.Photo, p.Seller.LastActiveAt),
            p.Images.OrderBy(i => i.SortOrder).Select(i => new ImageDto(i.Id, i.Data)).ToList(),
            p.Comments.OrderBy(c => c.CreatedAt).Select(c => ToDto(c, p.SellerId)).ToList()));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateProductRequest req)
    {
        if (ValidateImages(req.Images) is { } err) return Error(400, err);

        var product = new Product
        {
            SellerId = CurrentUserId,
            Name = req.Name.Trim(),
            Price = req.Price,
            Description = req.Description.Trim(),
            CreatedAt = DateTimeOffset.UtcNow,
            Images = req.Images.Select((data, i) => new ProductImage { Data = data, SortOrder = i }).ToList(),
        };
        db.Products.Add(product);
        await db.SaveChangesAsync();
        return StatusCode(201, new { product.Id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateProductRequest req)
    {
        var p = await db.Products.Include(x => x.Images).FirstOrDefaultAsync(x => x.Id == id);
        if (p is null) return Error(404, "Produk tidak ditemukan");
        if (p.SellerId != CurrentUserId) return Error(403, "Anda tidak memiliki akses ke produk ini");

        var kept = p.Images.Where(i => req.KeepImageIds.Contains(i.Id)).ToList();
        if (kept.Count + req.NewImages.Count is < 1 or > MaxImages) return Error(400, "Jumlah foto minimal 1 dan maksimal 10");
        if (ValidateImages(req.NewImages, allowEmpty: true) is { } err) return Error(400, err);

        db.ProductImages.RemoveRange(p.Images.Except(kept));
        var order = kept.Count == 0 ? 0 : kept.Max(i => i.SortOrder) + 1;
        p.Images.AddRange(req.NewImages.Select(data => new ProductImage { Data = data, SortOrder = order++ }));
        p.Name = req.Name.Trim();
        p.Price = req.Price;
        p.Description = req.Description.Trim();
        await db.SaveChangesAsync();
        return Ok(new MessageDto("Produk berhasil diperbarui"));
    }

    [HttpPatch("{id:int}/sold")]
    public async Task<IActionResult> MarkSold(int id)
    {
        var p = await db.Products.FindAsync(id);
        if (p is null) return Error(404, "Produk tidak ditemukan");
        if (p.SellerId != CurrentUserId) return Error(403, "Anda tidak memiliki akses ke produk ini");

        p.IsSold = true;
        await db.SaveChangesAsync();
        return Ok(new MessageDto("Produk ditandai sebagai SOLD"));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await db.Products.FindAsync(id);
        if (p is null) return Error(404, "Produk tidak ditemukan");
        if (p.SellerId != CurrentUserId) return Error(403, "Anda tidak memiliki akses ke produk ini");

        db.Products.Remove(p);
        await db.SaveChangesAsync();
        return Ok(new MessageDto("Produk berhasil dihapus"));
    }

    [HttpPost("{id:int}/comments")]
    public async Task<IActionResult> AddComment(int id, CreateCommentRequest req)
    {
        var me = CurrentUserId;
        var p = await db.Products.FindAsync(id);
        if (p is null || (p.IsSold && p.SellerId != me)) return Error(404, "Produk tidak ditemukan");

        var now = DateTimeOffset.UtcNow;
        var comment = new Comment { ProductId = id, UserId = me, Text = req.Text.Trim(), CreatedAt = now };
        db.Comments.Add(comment);
        // A buyer's comment notifies the seller.
        if (p.SellerId != me)
            db.Notifications.Add(new Notification { RecipientId = p.SellerId, SenderId = me, ProductId = id, Message = comment.Text, CreatedAt = now });
        await db.SaveChangesAsync();

        await db.Entry(comment).Reference(c => c.User).LoadAsync();
        return StatusCode(201, ToDto(comment, p.SellerId));
    }

    private static CommentDto ToDto(Comment c, int sellerId) =>
        new(c.Id, $"{c.User.FirstName} {c.User.LastName}".Trim(), c.UserId == sellerId, c.Text, c.CreatedAt);

    private static string? ValidateImages(List<string> images, bool allowEmpty = false)
    {
        if (!allowEmpty && images.Count is < 1 or > MaxImages) return "Jumlah foto minimal 1 dan maksimal 10";
        return images.Select(i => ValidateImage(i, MaxImageBytes)).FirstOrDefault(e => e is not null);
    }
}
