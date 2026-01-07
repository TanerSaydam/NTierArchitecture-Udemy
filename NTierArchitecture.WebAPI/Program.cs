using Carter;
using Microsoft.AspNetCore.RateLimiting;
using NTierArchitecture.Business;
using NTierArchitecture.Business.Options;
using NTierArchitecture.DataAccess;
using NTierArchitecture.WebAPI;
using Scalar.AspNetCore;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();

builder.Services.AddDataAccess(builder.Configuration);
builder.Services.AddBusiness();

builder.Services.AddCarter();

builder.Services.AddOpenApi();

builder.Services.AddExceptionHandler<ExceptionHandler>().AddProblemDetails();

builder.Services.AddCors();

builder.Services.AddResponseCompression(x => x.EnableForHttps = true);

builder.Services.AddRateLimiter(x =>
{
    x.AddFixedWindowLimiter("fixed", configure =>
    {
        configure.PermitLimit = 100;
        configure.Window = TimeSpan.FromSeconds(1);
        configure.QueueLimit = 100;
        configure.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
    });

    x.AddFixedWindowLimiter("auth-fixed", configure =>
    {
        configure.PermitLimit = 5;
        configure.Window = TimeSpan.FromMinutes(1);
        configure.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
    });
});

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
builder.Services.ConfigureOptions<JwtOptionsSetup>();

builder.Services.AddAuthentication().AddJwtBearer();
builder.Services.AddAuthorization();

var app = builder.Build();

app.MapOpenApi();
app.MapScalarApiReference();

app.UseCors(x => x
.AllowAnyMethod()
.AllowAnyOrigin()
.AllowAnyHeader()
.SetPreflightMaxAge(TimeSpan.FromMinutes(10)));

app.UseResponseCompression();

app.UseExceptionHandler();

app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapCarter();


app.Run();