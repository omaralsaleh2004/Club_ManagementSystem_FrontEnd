using ClubManagementSystemFrontEnd.Components;
using ClubManagementSystemFrontEnd.Dto;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Net.Http.Json;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddHttpClient();

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.AccessDeniedPath = "/access-denied";

        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStatusCodePagesWithReExecute("/not-found");
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();

// Shared method: create the authentication cookie.
async Task SignInUser(HttpContext context, AuthResponseDto result)
{
    var claims = new List<Claim>
    {
        new(ClaimTypes.NameIdentifier, result.Id.ToString()),
        new(ClaimTypes.Name, result.UserName),
        new(ClaimTypes.Email, result.Email),
        new(ClaimTypes.Role, result.Role),
        new("access_token", result.Token)
    };

    var identity = new ClaimsIdentity(
        claims,
        CookieAuthenticationDefaults.AuthenticationScheme);

    await context.SignInAsync(
        CookieAuthenticationDefaults.AuthenticationScheme,
        new ClaimsPrincipal(identity));
}

// LOGIN
app.MapPost("/auth/login", async (
    HttpRequest request,
    IHttpClientFactory factory,
    HttpContext context) =>
{
    var form = await request.ReadFormAsync();

    var login = new LoginDto
    {
        Email = form["Email"].ToString(),
        Password = form["Password"].ToString()
    };

    var client = factory.CreateClient();

    var response = await client.PostAsJsonAsync(
        "https://localhost:44374/api/Auth/login",
        login);

    if (!response.IsSuccessStatusCode)
        return Results.Redirect("/login?error=1");

    var result = await response.Content
        .ReadFromJsonAsync<AuthResponseDto>();

    if (result == null ||
        string.IsNullOrWhiteSpace(result.Token))
    {
        return Results.Redirect("/login?error=1");
    }

    await SignInUser(context, result);

    return Results.Redirect("/");
})
.AllowAnonymous();

// REGISTER
app.MapPost("/auth/register", async (
    HttpRequest request,
    IHttpClientFactory factory,
    HttpContext context) =>
{
    var form = await request.ReadFormAsync();

    var register = new RegisterDto
    {
        UserName = form["UserName"].ToString(),
        Email = form["Email"].ToString(),
        Password = form["Password"].ToString()
    };

    var client = factory.CreateClient();

    var response = await client.PostAsJsonAsync(
        "https://localhost:44374/api/Auth/register",
        register);

    if (!response.IsSuccessStatusCode)
        return Results.Redirect("/register?error=1");

    var result = await response.Content
        .ReadFromJsonAsync<AuthResponseDto>();

    if (result == null ||
        string.IsNullOrWhiteSpace(result.Token))
    {
        return Results.Redirect("/register?error=1");
    }

    await SignInUser(context, result);

    return Results.Redirect("/");
})
.AllowAnonymous();

// LOGOUT
app.MapPost("/auth/logout", async (HttpContext context) =>
{
    await context.SignOutAsync(
        CookieAuthenticationDefaults.AuthenticationScheme);

    return Results.Redirect("/login");
})
.RequireAuthorization();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
