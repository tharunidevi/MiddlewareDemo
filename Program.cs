using static System.Net.Mime.MediaTypeNames;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseExceptionHandler("/error");
app.UseStaticFiles();

app.Use(async (context, next) =>
{
    // Log the request method and path
    Console.WriteLine($"Request: {context.Request.Method} {context.Request.Path}");

    // Call the next middleware in the pipeline
    await next.Invoke();
});
app.Use(async (context, next) =>
{
if (context.Request.Query.TryGetValue("auth", out var authValue) && authValue == "secret")
{
    // If the auth query parameter is present and correct, continue to the next middleware
    await next.Invoke();
}else
{
    // If the auth query parameter is missing or incorrect, return a 401 Unauthorized response
    context.Response.StatusCode = 401;
    await context.Response.WriteAsync("Unauthorized");
}
});



app.MapGet("/", () => "Hello World!  from API");
app.MapGet("/error", () => ("An error occured"));

app.Run();

