var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

int requestCount = 0;
string validApiKey = "12345-ABCDE";

// Middleware C: Log request method and path
app.Use(async (context, next) =>
{
    Console.WriteLine($"Request logged: {context.Request.Method} {context.Request.Path}");
    await next();
});

// Middleware D: Check API Key
app.Use(async (context, next) =>
{
    if (!context.Request.Headers.TryGetValue("X-API-KEY", out var extractedApiKey))
    {
        context.Response.StatusCode = 403;
        await context.Response.WriteAsync("Forbidden: API Key is missing.");
        return;
    }

    if (!validApiKey.Equals(extractedApiKey))
    {
        context.Response.StatusCode = 403;
        await context.Response.WriteAsync("Forbidden: Invalid API Key.");
        return;
    }

    await next();
});

// Middleware B: Check query string for 'custom'
app.Use(async (context, next) =>
{
    if (context.Request.Query.ContainsKey("custom"))
    {
        await context.Response.WriteAsync("You've hit a custom middleware!");
        return;
    }

    await next();
});

// Middleware A: Count requests and return response
// We use Run here because it is a terminal middleware
app.Run(async context =>
{
    requestCount++;
    await context.Response.WriteAsync($"The amount of processed requests is {requestCount}.");
});

app.Run();
