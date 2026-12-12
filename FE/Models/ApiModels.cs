namespace FE.Models;

// Shapes of the Backend API (/api/v1) responses.

public record MessageDto(string Message);

public record UserDto(int Id, string Username, string FirstName, string LastName, DateOnly BirthDate,
    string Gender, string Phone, string Address, string? Photo);

public record LoginResponse(string Token, UserDto User);

public record ProductCard(int Id, string Name, decimal Price, string? Image, bool IsSold);

public record PagedResult<T>(List<T> Items, int Page, int PageSize, int TotalCount, int TotalPages);

public record ProductImage(int Id, string Data);

public record Seller(int Id, string Name, string? Photo, DateTimeOffset? LastActiveAt);

public record CommentItem(int Id, string UserName, bool IsSeller, string Text, DateTimeOffset CreatedAt);

public record ProductDetail(int Id, string Name, decimal Price, string Description, bool IsSold, bool IsOwner,
    Seller Seller, List<ProductImage> Images, List<CommentItem> Comments);

public record CreatedProduct(int Id);

public record NotificationItem(int Id, int ProductId, string SenderName, string Message, DateTimeOffset CreatedAt);
