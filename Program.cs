using Microsoft.AspNetCore.Authentication;
using UserManagementAPI.Authentication;
using UserManagementAPI.Middleware;
using UserManagementAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddSingleton<IUserService, InMemoryUserService>();
builder.Services
    .AddOptions<DevelopmentTokenOptions>()
    .BindConfiguration("Authentication");
builder.Services
    .AddAuthentication(DevelopmentTokenAuthenticationHandler.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, DevelopmentTokenAuthenticationHandler>(
        DevelopmentTokenAuthenticationHandler.SchemeName,
        _ => { });
builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().RequireAuthorization();
}

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseMiddleware<RequestAuditMiddleware>();
app.UseAuthorization();
app.MapControllers();

app.Run();
