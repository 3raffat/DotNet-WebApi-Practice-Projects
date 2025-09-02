var builder = WebApplication.CreateBuilder(args);

//DI Container (Configuring Dependencies)

var app = builder.Build();

// Middleware setup goes here 

app.Run();
