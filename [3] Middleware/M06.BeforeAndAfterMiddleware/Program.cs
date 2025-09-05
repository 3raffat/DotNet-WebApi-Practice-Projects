var builder = WebApplication.CreateBuilder(args);

//DI Container (Configuring Dependencies)

var app = builder.Build();

// Middleware setup goes here 


app.Use(async (context, next) =>
{
    await context.Response.WriteAsync("MW#1 BEFORE \n");
    await next();
    await context.Response.WriteAsync("MW#1 AFTER \n");

});
app.Use(async (context, next) =>
{
    await context.Response.WriteAsync("  MW#2 BEFORE \n");
    await next();
    await context.Response.WriteAsync("  MW#2 AFTER \n");
});
app.Use(async (context, next) =>
{
    await context.Response.WriteAsync("   MW#3 BEFORE \n");
    await next();
    await context.Response.WriteAsync("   MW#3 AFTER \n");
});
app.Run();
