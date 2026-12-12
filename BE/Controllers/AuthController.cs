using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BE.Data;
using BE.Dtos;
using BE.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace BE.Controllers;

[Route("api/v1/auth")]
public class AuthController(AppDbContext db, IConfiguration config) : ApiControllerBase
{
    private const int MaxFailedLogins = 5;
    private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(5);
    private static readonly PasswordHasher<User> Hasher = new();

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest req)
    {
        var username = req.Username.Trim();
        var today = DateOnly.FromDateTime(DateTime.Today);
        var birth = req.BirthDate!.Value;
        if (birth > today) return Error(400, "Tanggal lahir tidak boleh di masa depan");
        if (birth > today.AddYears(-13)) return Error(400, "Umur minimal 13 tahun");

        if (await db.Users.AnyAsync(u => u.Username == username))
            return Error(409, "Username telah digunakan, silakan pilih yang lain");

        var user = new User
        {
            Username = username,
            FirstName = req.FirstName.Trim(),
            LastName = req.LastName.Trim(),
            BirthDate = birth,
            Gender = req.Gender,
            Phone = req.Phone,
            Address = req.Address.Trim(),
            CreatedAt = DateTimeOffset.UtcNow,
        };
        user.PasswordHash = Hasher.HashPassword(user, req.Password);
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return StatusCode(201, new MessageDto("Registrasi berhasil!"));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Username == req.Username.Trim());
        if (user is null) return Error(401, "Username atau password salah");

        var now = DateTimeOffset.UtcNow;
        if (user.LockoutUntil > now) return Error(429, "Terlalu banyak percobaan, coba lagi nanti");

        if (Hasher.VerifyHashedPassword(user, user.PasswordHash, req.Password) == PasswordVerificationResult.Failed)
        {
            user.FailedLoginCount++;
            if (user.FailedLoginCount >= MaxFailedLogins)
            {
                user.FailedLoginCount = 0;
                user.LockoutUntil = now + LockoutDuration;
                await db.SaveChangesAsync();
                return Error(429, "Terlalu banyak percobaan, coba lagi nanti");
            }
            await db.SaveChangesAsync();
            return Error(401, "Username atau password salah");
        }

        user.FailedLoginCount = 0;
        user.LockoutUntil = null;
        user.LastActiveAt = now;
        await db.SaveChangesAsync();
        return Ok(new LoginResponse(CreateToken(user), ProfileController.ToDto(user)));
    }

    private string CreateToken(User user)
    {
        var jwt = config.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));
        var token = new JwtSecurityToken(
            issuer: jwt["Issuer"],
            audience: jwt["Audience"],
            claims: [new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), new Claim(ClaimTypes.Name, user.Username)],
            expires: DateTime.UtcNow.AddHours(double.Parse(jwt["ExpiresHours"]!)),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
