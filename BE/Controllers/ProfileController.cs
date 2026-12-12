using BE.Data;
using BE.Dtos;
using BE.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BE.Controllers;

[Authorize]
[Route("api/v1/profile")]
public class ProfileController(AppDbContext db) : ApiControllerBase
{
    private const int MaxPhotoBytes = 2 * 1024 * 1024;
    private static readonly PasswordHasher<User> Hasher = new();

    public static UserDto ToDto(User u) =>
        new(u.Id, u.Username, u.FirstName, u.LastName, u.BirthDate, u.Gender, u.Phone, u.Address, u.Photo);

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var user = await db.Users.FindAsync(CurrentUserId);
        return user is null ? Error(404, "User tidak ditemukan") : Ok(ToDto(user));
    }

    [HttpPut]
    public async Task<IActionResult> Update(UpdateProfileRequest req)
    {
        var user = await db.Users.FindAsync(CurrentUserId);
        if (user is null) return Error(404, "User tidak ditemukan");

        if (req.Photo is not null)
        {
            if (ValidateImage(req.Photo, MaxPhotoBytes) is { } err) return Error(400, err);
            user.Photo = req.Photo;
        }
        user.FirstName = req.FirstName.Trim();
        user.LastName = req.LastName?.Trim() ?? "";
        user.Phone = req.Phone;
        user.Address = req.Address.Trim();
        await db.SaveChangesAsync();
        return Ok(ToDto(user));
    }

    [HttpPut("password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest req)
    {
        var user = await db.Users.FindAsync(CurrentUserId);
        if (user is null) return Error(404, "User tidak ditemukan");

        if (Hasher.VerifyHashedPassword(user, user.PasswordHash, req.CurrentPassword) == PasswordVerificationResult.Failed)
            return Error(400, "Current password salah");

        user.PasswordHash = Hasher.HashPassword(user, req.NewPassword);
        await db.SaveChangesAsync();
        return Ok(new MessageDto("Password berhasil diperbarui"));
    }
}
