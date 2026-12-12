using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using FE.Models;
using FE.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FE.Pages;

[Authorize]
public class ProfileModel(ApiClient api) : PageModel
{
    public const int MaxPhotoBytes = 2 * 1024 * 1024;

    public UserDto Account { get; private set; } = null!;
    public ProfileInput Profile { get; set; } = new();
    public PasswordInput Password { get; set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        if (!await LoadAsync()) return RedirectToPage("/Dashboard");
        Profile = new ProfileInput { FirstName = Account.FirstName, LastName = Account.LastName, Phone = Account.Phone, Address = Account.Address };
        return Page();
    }

    // Each form posts to its own handler and binds only its own model, so the other form is never validated.
    public async Task<IActionResult> OnPostProfileAsync(ProfileInput profile)
    {
        Profile = profile;
        if (!await LoadAsync()) return RedirectToPage("/Dashboard");
        if (profile.Photo is not null)
            UiHelpers.ValidateImages(ModelState, "profile.Photo", [profile.Photo], MaxPhotoBytes, 1, 1);
        if (!ModelState.IsValid) return Page();

        var res = await api.PutAsync<UserDto>("api/v1/profile", new
        {
            firstName = profile.FirstName.Trim(),
            lastName = profile.LastName?.Trim(),
            phone = profile.Phone.Trim(),
            address = profile.Address.Trim(),
            photo = profile.Photo is null ? null : await UiHelpers.ToDataUrlAsync(profile.Photo),
        });
        if (!res.Ok)
        {
            this.Toast(res.Error!, error: true);
            return Page();
        }

        // Refresh the names shown in the header, keeping the same API token.
        await LoginModel.SignInAsync(HttpContext, res.Data!, User.FindFirstValue(ApiClient.TokenClaim)!);
        this.Toast("Profil berhasil disimpan");
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostPasswordAsync(PasswordInput password)
    {
        Password = password;
        if (!await LoadAsync()) return RedirectToPage("/Dashboard");
        Profile = new ProfileInput { FirstName = Account.FirstName, LastName = Account.LastName, Phone = Account.Phone, Address = Account.Address };
        if (!ModelState.IsValid) return Page();

        var res = await api.PutAsync<MessageDto>("api/v1/profile/password",
            new { currentPassword = password.CurrentPassword, newPassword = password.NewPassword });
        if (!res.Ok)
        {
            ModelState.AddModelError("password.CurrentPassword", res.Error!);
            return Page();
        }

        this.Toast("Password berhasil diperbarui");
        return RedirectToPage();
    }

    private async Task<bool> LoadAsync()
    {
        var res = await api.GetAsync<UserDto>("api/v1/profile");
        if (!res.Ok) this.Toast(res.Error!, error: true);
        else Account = res.Data!;
        return res.Ok;
    }

    public class ProfileInput
    {
        [Required(ErrorMessage = "First name wajib diisi"), StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(50)]
        public string? LastName { get; set; }

        [Required(ErrorMessage = "Phone number wajib diisi"), RegularExpression("^[0-9]{8,15}$", ErrorMessage = "Phone number hanya boleh angka (8-15 digit)")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address wajib diisi"), StringLength(255)]
        public string Address { get; set; } = string.Empty;

        public IFormFile? Photo { get; set; }
    }

    public class PasswordInput
    {
        [Required(ErrorMessage = "Current password wajib diisi")]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "New password wajib diisi"), StringLength(100, MinimumLength = 6, ErrorMessage = "Password minimal 6 karakter")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirm new password wajib diisi"), Compare(nameof(NewPassword), ErrorMessage = "Sandi baru tidak cocok")]
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }
}
