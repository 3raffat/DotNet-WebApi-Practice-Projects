var builder = WebApplication.CreateBuilder(args);
builder.Service.addControllers();
var app = builder.Build();

app.MapControllers();
app.Run();
