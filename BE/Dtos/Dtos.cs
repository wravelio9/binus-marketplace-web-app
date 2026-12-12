using System.ComponentModel.DataAnnotations;

namespace BE.Dtos;

public record MessageDto(string Message);

public class RegisterRequest
{
    [Required(ErrorMessage = "Username wajib diisi"), StringLength(50)]
    public string Username { get; set; } = "";
    [Required(ErrorMessage = "First name wajib diisi"), StringLength(50)]
    public string FirstName { get; set; } = "";
    [Required(ErrorMessage = "Last name wajib diisi"), StringLength(50)]
    public string LastName { get; set; } = "";
    [Required(ErrorMessage = "Password wajib diisi"), StringLength(100, MinimumLength = 6, ErrorMessage = "Password minimal 6 karakter")]
    public string Password { get; set; } = "";
    [Required(ErrorMessage = "Tanggal lahir wajib diisi")]
    public DateOnly? BirthDate { get; set; }
    [Required(ErrorMessage = "Gender wajib diisi"), RegularExpression("^(Male|Female)$", ErrorMessage = "Gender tidak valid")]
    public string Gender { get; set; } = "";
    [Required(ErrorMessage = "Phone number wajib diisi"), RegularExpression("^[0-9]{8,15}$", ErrorMessage = "Phone number hanya boleh angka (8-15 digit)")]
    public string Phone { get; set; } = "";
    [Required(ErrorMessage = "Address wajib diisi"), StringLength(255)]
    public string Address { get; set; } = "";
}

public class LoginRequest
{
    [Required] public string Username { get; set; } = "";
    [Required] public string Password { get; set; } = "";
}

public record UserDto(int Id, string Username, string FirstName, string LastName, DateOnly BirthDate,
    string Gender, string Phone, string Address, string? Photo);

public record LoginResponse(string Token, UserDto User);

public class UpdateProfileRequest
{
    [Required(ErrorMessage = "First name wajib diisi"), StringLength(50)]
    public string FirstName { get; set; } = "";
    [StringLength(50)]
    public string? LastName { get; set; }
    [Required(ErrorMessage = "Phone number wajib diisi"), RegularExpression("^[0-9]{8,15}$", ErrorMessage = "Phone number hanya boleh angka (8-15 digit)")]
    public string Phone { get; set; } = "";
    [Required(ErrorMessage = "Address wajib diisi"), StringLength(255)]
    public string Address { get; set; } = "";
    /// <summary>New photo as data URL; null keeps the current photo.</summary>
    public string? Photo { get; set; }
}

public class ChangePasswordRequest
{
    [Required(ErrorMessage = "Current password wajib diisi")]
    public string CurrentPassword { get; set; } = "";
    [Required(ErrorMessage = "New password wajib diisi"), StringLength(100, MinimumLength = 6, ErrorMessage = "Password minimal 6 karakter")]
    public string NewPassword { get; set; } = "";
}

public class CreateProductRequest
{
    [Required(ErrorMessage = "Item name wajib diisi"), StringLength(100)]
    public string Name { get; set; } = "";
    [Range(1, 1_000_000_000_000, ErrorMessage = "Harga harus lebih besar dari 0")]
    public decimal Price { get; set; }
    [Required(ErrorMessage = "Description wajib diisi"), StringLength(2000, ErrorMessage = "Description maksimal 2000 karakter")]
    public string Description { get; set; } = "";
    [MinLength(1, ErrorMessage = "Minimal 1 foto"), MaxLength(10, ErrorMessage = "Maksimal 10 foto")]
    public List<string> Images { get; set; } = [];
}

public class UpdateProductRequest
{
    [Required(ErrorMessage = "Item name wajib diisi"), StringLength(100)]
    public string Name { get; set; } = "";
    [Range(1, 1_000_000_000_000, ErrorMessage = "Harga harus lebih besar dari 0")]
    public decimal Price { get; set; }
    [Required(ErrorMessage = "Description wajib diisi"), StringLength(2000, ErrorMessage = "Description maksimal 2000 karakter")]
    public string Description { get; set; } = "";
    public List<int> KeepImageIds { get; set; } = [];
    public List<string> NewImages { get; set; } = [];
}

public class CreateCommentRequest
{
    [Required(ErrorMessage = "Komentar tidak boleh kosong"), StringLength(500, ErrorMessage = "Komentar maksimal 500 karakter")]
    public string Text { get; set; } = "";
}

public record ProductCardDto(int Id, string Name, decimal Price, string? Image, bool IsSold);

public record PagedResult<T>(List<T> Items, int Page, int PageSize, int TotalCount, int TotalPages);

public record ImageDto(int Id, string Data);

public record SellerDto(int Id, string Name, string? Photo, DateTimeOffset? LastActiveAt);

public record CommentDto(int Id, string UserName, bool IsSeller, string Text, DateTimeOffset CreatedAt);

public record ProductDetailDto(int Id, string Name, decimal Price, string Description, bool IsSold, bool IsOwner,
    SellerDto Seller, List<ImageDto> Images, List<CommentDto> Comments);

public record NotificationDto(int Id, int ProductId, string SenderName, string Message, DateTimeOffset CreatedAt);
