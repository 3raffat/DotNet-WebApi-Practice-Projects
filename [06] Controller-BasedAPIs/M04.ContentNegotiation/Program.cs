using M04.ContentNegotiation.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
{
    options.ReturnHttpNotAcceptable = true; //406
}).AddXmlSerializerFormatters();

builder.Services.AddSingleton<ProductRepository>();
var app = builder.Build();

app.MapControllers();

app.Run();
