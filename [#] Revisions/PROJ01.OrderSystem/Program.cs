using PROJ01.OrderSystem.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDatabase(builder.Configuration["sqlConnection"]);

builder.Services.AddRepositories();

var app = builder.Build();

app.MapControllers();

app.Run();
