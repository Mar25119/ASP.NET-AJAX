namespace WebAppLifecycle;

public class LifecycleMiddleware
{
    private readonly RequestDelegate _next;
    private static readonly string[] IgnoredPaths = { "/favicon.ico", "/.well-known", "/css", "/js" };

    public LifecycleMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        bool isService = IgnoredPaths.Any(p =>
            context.Request.Path.StartsWithSegments(p, StringComparison.OrdinalIgnoreCase));

        var user = context.User.Identity?.Name ?? "аноним";

        if (!isService)
            Console.WriteLine($"[1. Middleware] Запрос: {context.Request.Method} {context.Request.Path} | Пользователь: {user}");

        await _next(context);

        if (!isService)
            Console.WriteLine($"[3. Middleware] Ответ: {context.Response.StatusCode}");
    }
}