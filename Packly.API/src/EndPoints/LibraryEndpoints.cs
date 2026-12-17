using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Packly.API.src.Extensions;
using Packly.API.src.Services;
using Packly.Models.DTOs;
using Packly.Models.DTOs.Library;
using Packly.Models.Enum;

namespace Packly.API.src.EndPoints;

public static class LibraryEndpoints
{
    public static void LibraryRoutes(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1").WithTags("Library");


        group.MapPost("libraries/", async ([FromServices] ILibraryService service, [FromBody] LibraryFilterDto? filter, CancellationToken ct) =>
        {
            filter ??= new LibraryFilterDto();

            if (filter.Page < 1 || filter.PageSize < 1 || filter.PageSize > 100)
                return Results.BadRequest(new ErrResDto { Message = "Page must be at least 1 and page size must be between 1 and 100." });

            var res = await service.GetPublicLibrariesAsync(filter, ct);

            return res is not null
                                ? Results.Ok(res)
                                : Results.BadRequest(new ErrResDto { Message = "Unable to retrieve libraries." });
        });


        group.MapPost("libraries/mine", async ([FromServices] ILibraryService service, [FromBody] LibraryFilterDto? filter, ClaimsPrincipal user, CancellationToken ct) =>
        {
            filter ??= new LibraryFilterDto();

            if (filter.Page < 1 || filter.PageSize < 1 || filter.PageSize > 100)
                return Results.BadRequest(new ErrResDto { Message = "Page must be at least 1 and page size must be between 1 and 100." });

            var userId = user.GetExtractedId();
            var res = await service.GetOwnedLibrariesAsync(userId, filter, ct);


            return res is not null
                                ? Results.Ok(res)
                                : Results.BadRequest(new ErrResDto { Message = "Unable to retrieve libraries." });
        })
        .RequireAuthorization();


        group.MapGet("libraries/{libraryId:guid}", async ([FromServices] ILibraryService service, [FromRoute] Guid libraryId, ClaimsPrincipal user, CancellationToken ct) =>
        {
            var userId = user.GetExtractedId();
            var role = user.GetExtractedRole();

            var res = await service.GetLibraryAsync(userId, role, libraryId, ct);

            return res is not null
                                ? Results.Ok(res)
                                : Results.NotFound(new ErrResDto { Message = "Library not found." });
        })
        .RequireAuthorization();


        group.MapPost("admin/libraries", async ([FromServices] ILibraryService service, [FromBody] LibraryFilterDto? filter, ClaimsPrincipal user, CancellationToken ct) =>
        {
            filter ??= new LibraryFilterDto();
            var role = user.GetExtractedRole();
            if (role != Role.Admin)
                return Results.Unauthorized();

            if (filter.Page < 1 || filter.PageSize < 1 || filter.PageSize > 100)
                return Results.BadRequest(new ErrResDto { Message = "Page must be at least 1 and page size must be between 1 and 100." });

            var res = await service.GetAdminLibrariesAsync(filter, ct);

            return res is not null
                               ? Results.Ok(res)
                               : Results.NotFound(new ErrResDto { Message = "Library not found." });
        })
        .RequireAuthorization();


        group.MapPost("libraries/create", async ([FromServices] ILibraryService service, [FromBody] CreateLibraryDto dto, ClaimsPrincipal user, CancellationToken ct) =>
        {
            var userId = user.GetExtractedId();
            var role = user.GetExtractedRole();

            var res = await service.CreateLibraryAsync(userId, dto, ct);

            return res is not null
                               ? Results.Ok(res)
                               : Results.BadRequest(new ErrResDto { Message = "Unable to create library." });
        })
        .RequireAuthorization();


        group.MapPut("libraries/edit/{libraryId:guid}", async ([FromServices] ILibraryService service, [FromBody] EditLibraryDto dto, [FromRoute] Guid libraryId, ClaimsPrincipal user, CancellationToken ct) =>
        {
            var userId = user.GetExtractedId();
            var role = user.GetExtractedRole();

            var res = await service.EditLibraryAsync(userId, role, libraryId, dto, ct);

            return res is not null
                               ? Results.Ok(res)
                               : Results.BadRequest(new ErrResDto { Message = "Unable to edit library." });
        })
        .RequireAuthorization();

        group.MapPut("admin/libraries/edit/{libraryId:guid}/st", async ([FromServices] ILibraryService service, [FromRoute] Guid libraryId, [FromBody] Status status, ClaimsPrincipal user, CancellationToken ct) =>
        {
            var userId = user.GetExtractedId();
            var role = user.GetExtractedRole();

            if (!Enum.IsDefined(status))
                return Results.BadRequest(new ErrResDto { Message = "Invalid status." });

            var res = await service.SetLibraryStatusAsync(role, libraryId, status, ct);

            return res is not null
                               ? Results.Ok(res)
                               : Results.BadRequest(new ErrResDto { Message = "Unable to change library status." });
        })
        .RequireAuthorization();


        group.MapDelete("admin/libraries/{libraryId:guid}", async ([FromServices] ILibraryService service, [FromRoute] Guid libraryId, ClaimsPrincipal user, CancellationToken ct) =>
        {
            var userId = user.GetExtractedId();
            var role = user.GetExtractedRole();

            var res = await service.SoftDeleteLibraryAsync(userId, role, libraryId, ct);

            return res is not null
                               ? Results.Ok(res)
                               : Results.BadRequest(new ErrResDto { Message = "Unable to soft delete ibrary." });
        })
        .RequireAuthorization();


        group.MapDelete("admin/libraries/{libraryId:guid}/pe", async ([FromServices] ILibraryService service, [FromRoute] Guid libraryId, ClaimsPrincipal user, CancellationToken ct) =>
        {
            var userId = user.GetExtractedId();
            var role = user.GetExtractedRole();

            var res = await service.HardDeleteLibraryAsync(userId, role, libraryId, ct);

            return res is not null
                               ? Results.Ok(res)
                               : Results.BadRequest(new ErrResDto { Message = "Unable to permanently delete ibrary." });
        })
        .RequireAuthorization();
    }
}
