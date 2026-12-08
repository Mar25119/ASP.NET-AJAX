using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.Text;
using System.Security.Cryptography;
using WebAppLifecycle;

var builder = WebApplication.CreateBuilder(args);

record User(string Username, string PasswordHash, string[] Roles);

static class UserStore
{
    public static readonly Dictionary<string, User> Users = new()
    {
        ["alice"] = new("alice", Hash("p@ss"), new[] { "user", "admin" }),
        ["bob"]   = new("bob",   Hash("p@ss"), new[] { "user" })
    };

    public static string Hash(string s) =>
        Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(s)));

    public static bool Verify(string u, string p) =>
        Users.TryGetValue(u, out var user) && user.PasswordHash == Hash(p);
}

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = ".WebApp.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.LoginPath = "/login";
        options.LogoutPath = "/logout";
        options.AccessDeniedPath = "/forbidden";
    });

builder.Services.AddAuthorization();
builder.Services.AddAntiforgery();

var app = builder.Build();

app.UseMiddleware<LifecycleMiddleware>();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/login", (HttpContext ctx) =>
{
    var tokens = ctx.RequestServices.GetRequiredService<IAntiforgery>();
    var pair = tokens.GetAndStoreTokens(ctx);
    return Results.Ok(new { csrf = pair.RequestToken });
});

app.MapPost("/login", async (HttpContext ctx, LoginDto dto) =>
{
    if (!UserStore.Verify(dto.Username, dto.Password))
        return Results.Unauthorized(new { error = "Неверный логин или пароль" });

    var user = UserStore.Users[dto.Username];
    var claims = new List<Claim>
    {
        new(ClaimTypes.Name, user.Username),
        new(ClaimTypes.NameIdentifier, user.Username),
        new("sid", Guid.NewGuid().ToString("N"))
    };
    claims.AddRange(user.Roles.Select(r => new Claim(ClaimTypes.Role, r)));

    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    var principal = new ClaimsPrincipal(identity);

    await ctx.SignInAsync(
        CookieAuthenticationDefaults.AuthenticationScheme,
        principal,
        new AuthenticationProperties
        {
            IsPersistent = dto.RememberMe,
            ExpiresUtc = DateTimeOffset.UtcNow.AddHours(dto.RememberMe ? 168 : 8),
            AllowRefresh = true
        });

    return Results.Ok(new { user = user.Username, roles = user.Roles });
}).RequireAntiforgery();

app.MapPost("/logout", async (HttpContext ctx) =>
{
    await ctx.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Ok(new { message = "Выход выполнен" });
}).RequireAntiforgery();

app.MapGet("/me", (HttpContext ctx) =>
    ctx.User.Identity?.IsAuthenticated == true
        ? Results.Ok(new
        {
            name = ctx.User.Identity!.Name,
            roles = ctx.User.FindAll(ClaimTypes.Role).Select(c => c.Value)
        })
        : Results.Unauthorized())
   .RequireAuthorization();

app.MapPost("/api/submit", async (HttpContext ctx) =>
{
    Console.WriteLine("[2. Endpoint] Обработка данных формы на сервере");

    using var reader = new StreamReader(ctx.Request.Body);
    var body = await reader.ReadToEndAsync();

    return Results.Ok(new
    {
        message = $"Данные приняты, пользователь: {ctx.User.Identity?.Name}",
        timestamp = DateTime.Now.ToString("HH:mm:ss"),
        receivedData = body
    });
}).RequireAuthorization();

app.MapGet("/forbidden", () => Results.Content(
    "<h2>403 — Доступ запрещён</h2><a href='/'>На главную</a>",
    "text/html"));

app.Run();

record LoginDto(string Username, string Password, bool RememberMe);