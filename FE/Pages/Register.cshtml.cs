using System.ComponentModel.DataAnnotations;
using System.Net;
using FE.Models;
using FE.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FE.Pages;

public class RegisterModel(ApiClient api) : PageModel
{
    public const int MinAge = 13;

    [BindProperty]
    public RegisterInput Input { get; set; } = new();

    public IActionResult OnGet()
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToPage("/Dashboard");
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        if (Input.BirthDate > today)
            ModelState.AddModelError("Input.BirthDate", "Tanggal lahir tidak boleh di masa depan");
        else if (Input.BirthDate > today.AddYears(-MinAge))
            ModelState.AddModelError("Input.BirthDate", $"Umur minimal {MinAge} tahun");
        if (!ModelState.IsValid) return Page();

        var res = await api.PostAsync<MessageDto>("api/v1/auth/register", new
        {
            username = Input.Username.Trim(),
            firstName = Input.FirstName.Trim(),
            lastName = Input.LastName.Trim(),
            password = Input.Password,
            birthDate = Input.BirthDate,
            gender = Input.Gender,
            phone = Input.Phone.Trim(),
            address = Input.Address.Trim(),
        });

        if (res.Status == HttpStatusCode.Conflict)
        {
            ModelState.AddModelError("Input.Username", "Username telah digunakan, silakan pilih yang lain");
            return Page();
        }
        if (!res.Ok)
        {
            this.Toast(res.Error!, error: true);
            return Page();
        }

        this.Toast("Registrasi berhasil!");
        return RedirectToPage("/Login");
    }

    public class RegisterInput
    {
        [Required(ErrorMessage = "Username wajib diisi"), StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "First name wajib diisi"), StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name wajib diisi"), StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password wajib diisi"), StringLength(100, MinimumLength = 6, ErrorMessage = "Password minimal 6 karakter")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Re-type password wajib diisi"), Compare(nameof(Password), ErrorMessage = "Kata sandi tidak cocok")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tanggal lahir wajib diisi")]
        public DateOnly? BirthDate { get; set; }

        [Required(ErrorMessage = "Gender wajib diisi")]
        public string Gender { get; set; } = "Male";

        [Required(ErrorMessage = "Phone number wajib diisi"), RegularExpression("^[0-9]{8,15}$", ErrorMessage = "Phone number hanya boleh angka (8-15 digit)")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address wajib diisi"), StringLength(255)]
        public string Address { get; set; } = string.Empty;
    }
}
