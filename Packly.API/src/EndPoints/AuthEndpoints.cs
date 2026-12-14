using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Packly.API.src.Extensions;
using Packly.API.src.Services;
using Packly.Models.DTOs;
using Packly.Models.DTOs.User;



namespace Packly.API.src.EndPoints;

public static class AuthEndpoints
{
    public static void AuthRoutes(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/auth").WithTags("Auth");


        group.MapPost("/login", async ([FromServices] IAuthService services, [FromBody] LoginDto loginData, CancellationToken ct) =>
        {
            var res = await services.LoginAsync(loginData, ct);
            return res != null ? Results.Ok(res) : Results.Json(new ErrResDto { Message = "Invalid username or password" }, statusCode: 401);
        });



        group.MapPost("/register", async ([FromServices] IAuthService services, [FromBody] RegisterDto registerData, CancellationToken ct) =>
        {
            var res = await services.RegisterAsync(registerData, ct);
            return res != null ? Results.Ok(res) : Results.BadRequest(new ErrResDto { Message = "Invalid username or password" });
        });



        group.MapPost("/update", async ([FromServices] IAuthService services, ClaimsPrincipal user, UpdateUserDto updateData, CancellationToken ct) =>
        {
            var res = await services.UpdateUserAsync(user.GetExtractedId(), updateData, ct);
            return res != null ? Results.Ok(res) : Results.BadRequest(new ErrResDto { Message = "Invalid user" });

        }).RequireAuthorization();



        group.MapDelete("/delete", async ([FromServices] IAuthService services, ClaimsPrincipal user, CancellationToken ct) =>
        {
            var res = await services.DeleteUserAsync(user.GetExtractedId(), ct);
            return res != null ? Results.Ok(res) : Results.BadRequest(new ErrResDto { Message = "Invalid user" });

        }).RequireAuthorization();



        group.MapGet("/me", async ([FromServices] IAuthService services, ClaimsPrincipal user, CancellationToken ct) =>
        {
            var res = await services.MeAsync(user.GetExtractedId(), ct);
            return res != null ? Results.Ok(res) : Results.BadRequest(new ErrResDto { Message = "Invalid user" });

        }).RequireAuthorization();
    }
}