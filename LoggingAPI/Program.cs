using Serilog;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers(); // Enables controller support


Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/myapp.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();
builder.Host.UseSerilog();

//we add the below two methods to create out logging infrastructure in basic asp.net logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

var app = builder.Build();

//for centralized error handeling, we're going to add a middleware that handles exceptions.
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error{ex}");
        context.Response.StatusCode = 500;
        await context.Response.WriteAsync("An unexpected error occured. Please try again later.");
    }
});
app.MapControllers();

app.Run();