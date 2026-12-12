using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Security.Claims;
using FE.Models;
using FE.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FE.Pages;

public class LoginModel(ApiClient api) : PageModel
{
    [BindProperty]
    public LoginInput Input { get; set; } = new();

    public IActionResult OnGet()
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToPage("/Dashboard");
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();

        var res = await api.PostAsync<LoginResponse>("api/v1/auth/login",
            new { username = Input.Username.Trim(), password = Input.Password });
        if (!res.Ok)
        {
            this.Toast(res.Status switch
            {
                HttpStatusCode.TooManyRequests => "Terlalu banyak percobaan, coba lagi nanti",
                HttpStatusCode.Unauthorized or HttpStatusCode.BadRequest => "Username atau password salah",
                _ => res.Error!,
            }, error: true);
            return Page();
        }

        await SignInAsync(HttpContext, res.Data!.User, res.Data.Token);
        return RedirectToPage("/Dashboard");
    }

    /// <summary>Stores the user's names and the API token in the auth cookie.</summary>
    public static Task SignInAsync(HttpContext http, UserDto user, string token)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.GivenName, user.FirstName),
            new(ClaimTypes.Surname, user.LastName),
            new(ApiClient.TokenClaim, token),
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        return http.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
    }

    public class LoginInput
    {
        [Required(ErrorMessage = "Username wajib diisi")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password wajib diisi")]
        public string Password { get; set; } = string.Empty;
    }
}
