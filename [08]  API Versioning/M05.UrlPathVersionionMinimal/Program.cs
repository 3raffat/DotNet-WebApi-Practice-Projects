
using Asp.Versioning;
using M05.UrlPathVersionionMinimal.Data;
using M05.UrlPathVersionionMinimal.Endpoints.V1;
using M05.UrlPathVersionionMinimal.Endpoints.V2;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ProductRepository>();

builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0); //1.0
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
    options.ApiVersionReader = new UrlSegmentApiVersionReader(); // /api/v1/product....
});


var app = builder.Build();

var ApiVersionSet = app.NewApiVersionSet()
        .HasApiVersion(new ApiVersion(1))
        .HasApiVersion(new ApiVersion(2))
        .ReportApiVersions()
        .Build();
;

app.MapProductEndpointsV1(ApiVersionSet);
app.MapProductEndpointsV2(ApiVersionSet);

app.Run();
