using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;

namespace UserManagementAPI.Authentication;

public sealed class DevelopmentTokenAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    IOptionsMonitor<DevelopmentTokenOptions> tokenOptions,
    IHostEnvironment environment)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "Bearer";
    private const int MaximumTokenLength = 4096;
    private static int _configurationWarningLogged;

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!environment.IsDevelopment())
        {
            return Task.FromResult(AuthenticateResult.Fail(
                "Development token authentication is only available in Development."));
        }

        if (!Request.Headers.TryGetValue(HeaderNames.Authorization, out var authorizationHeader))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        if (!AuthenticationHeaderValue.TryParse(authorizationHeader.ToString(), out var header)
            || !string.Equals(header.Scheme, SchemeName, StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult(AuthenticateResult.Fail("Invalid bearer token."));
        }

        var suppliedToken = header.Parameter;
        if (string.IsNullOrWhiteSpace(suppliedToken) || suppliedToken.Length > MaximumTokenLength)
        {
            return Task.FromResult(AuthenticateResult.Fail("Invalid bearer token."));
        }

        var expectedToken = tokenOptions.CurrentValue.DevelopmentToken;
        if (string.IsNullOrWhiteSpace(expectedToken)
            || expectedToken.Length is < 32 or > MaximumTokenLength)
        {
            if (Interlocked.Exchange(ref _configurationWarningLogged, 1) == 0)
            {
                Logger.LogError(
                    "Development bearer token is missing or invalid. Configure Authentication:DevelopmentToken in User Secrets.");
            }

            return Task.FromResult(AuthenticateResult.Fail("Authentication is not configured."));
        }

        var suppliedHash = SHA256.HashData(Encoding.UTF8.GetBytes(suppliedToken));
        var expectedHash = SHA256.HashData(Encoding.UTF8.GetBytes(expectedToken));
        if (!CryptographicOperations.FixedTimeEquals(suppliedHash, expectedHash))
        {
            return Task.FromResult(AuthenticateResult.Fail("Invalid bearer token."));
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "local-development"),
            new Claim(ClaimTypes.Name, "local-development")
        };
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, SchemeName));
        var ticket = new AuthenticationTicket(principal, SchemeName);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
