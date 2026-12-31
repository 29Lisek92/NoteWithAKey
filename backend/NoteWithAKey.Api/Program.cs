using System.Threading.RateLimiting;
using Scalar.AspNetCore;
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy("fixed", HttpContent =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: HttpContent.Connection.RemoteIpAddress?.ToString() ??  "Unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("https://localhost:4200", "https://29Lisek92.github.io").AllowAnyHeader().AllowAnyMethod();
    });
});
builder.Services.AddHostedService<NoteWithAKey.Api.Services.NoteCleanUpService>();
builder.Services.AddExceptionHandler<NoteWithAKey.Api.Exception.GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<NoteWithAKey.Api.Services.PasswordHasher>();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    
}

app.UseHttpsRedirection();
app.UseCors("AllowAngular");
app.UseRateLimiter();
app.MapControllers();
app.Run();