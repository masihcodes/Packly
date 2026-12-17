using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using Packly.Models.JWT;
using Packly.Models.Enum;
using Packly.API.src.DB;
using Packly.Models.DTOs;
using Packly.API.src.Services;

namespace Packly.API.src.Extensions;

public static class AuthExtensions
{
    public static void AddJwt(this IServiceCollection service, IConfiguration config)
    {
        service.AddOptions<JwtOptions>()
            .Bind(config.GetSection("Jwt"))
            .Validate(jwt => !string.IsNullOrWhiteSpace(jwt.Key) && Encoding.UTF8.GetByteCount(jwt.Key) >= 32, "Jwt:Key must be at least 32 UTF-8 bytes.")
            .Validate(jwt => !string.IsNullOrWhiteSpace(jwt.Issuer) && !string.IsNullOrWhiteSpace(jwt.Audience), "Jwt:Issuer and Jwt:Audience are required.")
            .Validate(jwt => jwt.ExpireMinutes > 0, "Jwt:ExpireMinutes must be greater than zero.")
            .ValidateOnStart();

        service.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        service.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme).Configure<IOptions<JwtOptions>>((options, jwtOptions) =>
        {
            var jwt = jwtOptions.Value;

            options.MapInboundClaims = false;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                RequireSignedTokens = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
                ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                ValidateIssuer = true,
                ValidIssuer = jwt.Issuer,
                ValidateAudience = true,
                ValidAudience = jwt.Audience,
                ValidateLifetime = true,
                RequireExpirationTime = true,
                ClockSkew = TimeSpan.Zero,
                RoleClaimType = ClaimTypes.Role
            };

            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    if (context.Request.Cookies.TryGetValue("access_token", out var token))
                        context.Token = token;

                    return Task.CompletedTask;
                },

                OnTokenValidated = async context =>
                {
                    string? sub = context.Principal?.FindFirstValue("sub");
                    string? name = context.Principal?.FindFirstValue(ClaimTypes.Name);
                    string? email = context.Principal?.FindFirstValue(ClaimTypes.Email);
                    string? role = context.Principal?.FindFirstValue(ClaimTypes.Role);

                    bool hasValidId = Guid.TryParse(sub, out var id) && id != Guid.Empty;
                    bool hasValidRole = role is not null && Enum.IsDefined(typeof(Role), role);

                    if (!hasValidId || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || !hasValidRole)
                    {
                        context.Fail("The token does not contain a valid sub, Name, Email, or Role.");
                        return;
                    }



                    var db = context.HttpContext.RequestServices.GetRequiredService<Db>();
                    bool userExists = await db.Users.AnyAsync(user => user.Id == id && !user.IsDeleted, context.HttpContext.RequestAborted);
                    if (!userExists)
                    {
                        context.Fail("The token user does not exist or has been deleted.");
                        return;
                    }
                },

                OnChallenge = async context =>
                {
                    context.HandleResponse();

                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    context.Response.Headers["WWW-Authenticate"] = "Bearer";

                    await context.Response.WriteAsJsonAsync(new ErrResDto
                    {
                        Message = "UNAUTHORIZED, The access token is missing, expired, or invalid."
                    });
                },

                // OnMessageReceived = async context =>
                // {
                //     var request = context.Request;

                //     if (!request.HasJsonContentType() || request.ContentLength == 0)
                //     {
                //         return;
                //     }

                //     request.EnableBuffering();

                //     try
                //     {
                //         using var document = await JsonDocument.ParseAsync(
                //             request.Body,
                //             cancellationToken: context.HttpContext.RequestAborted);

                //         var root = document.RootElement;

                //         if (root.ValueKind == JsonValueKind.Object &&
                //             root.TryGetProperty("access_token", out var tokenElement) &&
                //             tokenElement.ValueKind == JsonValueKind.String)
                //         {
                //             context.Token = tokenElement.GetString();
                //         }
                //     }
                //     catch (JsonException)
                //     {
                //         context.Fail("Die Anfrage enthält ungültiges JSON.");
                //     }
                //     finally
                //     {
                //         request.Body.Position = 0;
                //     }
                // }
            };
        });

        service.AddAuthorization();
        service.AddScoped<IAuthService, AuthService>();
    }
}

