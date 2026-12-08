using WebAppLifecycle;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDefaultFiles();

app.UseStaticFiles();

app.UseMiddleware<LifecycleMiddleware>();

app.MapPost("/api/submit", async (HttpContext context) =>
{
    Console.WriteLine("[2. Endpoint] Обработка данных формы на сервере");
    
    using var reader = new StreamReader(context.Request.Body);
    var body = await reader.ReadToEndAsync();
    
    return Results.Ok(new 
    { 
        message = "Данные успешно получены и обработаны!", 
        timestamp = DateTime.Now.ToString("HH:mm:ss"),
        receivedData = body 
    });
});

app.Run();