var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
var app = builder.Build();


app.MapFallback((HttpContext context) => {
    context.Response.StatusCode = StatusCodes.Status404NotFound;
    return context.Response.WriteAsync("Page not found");
});
app.UseRouting();
app.MapControllers();
app.Run();
