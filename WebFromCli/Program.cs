var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/who", () =>
{
    // Return hardcoded user credentials
    return new { FirstName = "Ivan", LastName = "Ivanov" };
});

app.MapGet("/time", () =>
{
    // Return current server time
    return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
});

app.Run();