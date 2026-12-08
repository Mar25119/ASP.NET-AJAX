namespace WebAppLifecycle;

public class LifecycleMiddleware
{
    private readonly RequestDelegate _next;

    public LifecycleMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        Console.WriteLine($"[1. Middleware] Начало обработки запроса: {context.Request.Method} {context.Request.Path}");
        
        await _next(context);
        
        Console.WriteLine($"[3. Middleware] Завершение обработки ответа. Статус код: {context.Response.StatusCode}");
    }
}