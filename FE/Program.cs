using FE.Models;
using FE.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Up to 10 photos x 5MB per listing.
builder.WebHost.ConfigureKestrel(o => o.Limits.MaxRequestBodySize = 60 * 1024 * 1024);

builder.Services.AddRazorPages();
builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient<ApiClient>(c =>
{
    c.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]!);
    c.Timeout = TimeSpan.FromSeconds(60);
});

// The API's JWT is kept inside this auth cookie (browser storage); logout deletes it.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login";
        options.AccessDeniedPath = "/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(24); // same lifetime as the API token
    });
builder.Services.AddAuthorization();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Expired/invalid API token: drop the cookie and send the user back to Login.
app.Use(async (context, next) =>
{
    try { await next(); }
    catch (ApiUnauthorizedException)
    {
        await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        context.Response.Redirect("/Login");
    }
});

app.MapRazorPages();

// Notification bell dropdown data (fetched by site.js).
app.MapGet("/notifications", async (ApiClient api) =>
{
    var res = await api.GetAsync<List<NotificationItem>>("api/v1/notifications");
    return res.Ok ? Results.Ok(res.Data) : Results.Problem(res.Error, statusCode: (int)res.Status);
}).RequireAuthorization();

// Fallback unknown routes to Dashboard (which redirects unauthenticated users to Login).
app.MapFallback(() => Results.Redirect("/Dashboard"));

app.Run();
