
using M05.GlobalErrorHandling.Endpoints;
using M05.GlobalErrorHandling.Exceptions;
var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();

builder.Services.AddProblemDetails(_options =>
{
    _options.CustomizeProblemDetails = (_context) =>
    {
        _context.ProblemDetails.Instance = $"{_context.HttpContext.Request.Method}{_context.HttpContext.Request.Path}";
        _context.ProblemDetails.Extensions.Add("requestId", _context.HttpContext.TraceIdentifier);
    };
});
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
var app = builder.Build();

app.UseExceptionHandler();

app.UseStatusCodePages();

app.MapControllers();

app.MapErrorEndpoints();

app.Run();
