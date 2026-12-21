using System.IO;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using short_url_ni_allen_220.Modules;

var builder = WebApplication.CreateBuilder(args);

mdlVarConst.Configure(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors();
app.MapControllers();

app.MapGet("/", () =>
{
    var frontendPath = Path.GetFullPath(Path.Combine(app.Environment.ContentRootPath, "..", "short_url_frontend.html"));
    return File.Exists(frontendPath)
        ? Results.File(frontendPath, "text/html")
        : Results.NotFound("short_url_frontend.html not found.");
});

app.Run();
