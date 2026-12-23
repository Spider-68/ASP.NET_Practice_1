var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hi ASP.NET");
app.MapGet("/hello/{name}", (string name) => $"Hello, {name}!");
app.MapGet("/api/info", () => new { message = "My first application on ASP.NET is running right now!", time = DateTime.Now });

app.Run();
