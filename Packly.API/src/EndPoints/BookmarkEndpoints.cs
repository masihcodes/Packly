using System;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Packly.API.src.DB;
using Packly.API.src.Extensions;
using Packly.Models.DTOs;
using Packly.Models.DTOs.Bookmark;
using Packly.Models.DTOs.Library;
using Packly.Models.Entities;
using Packly.Models.Enum;

namespace Packly.API.src.EndPoints;

public static class BookmarkEndpoints
{
    public static void BookmarkRoutes(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/bookmarks").WithTags("Bookmarks");

        // group.MapGet("/", async (Db db, ClaimsPrincipal user, CancellationToken ct) =>
        // {
        //     var userId = user.GetExtractedId();

        //     var bookmarks = await db.Bookmarks.Where(b => b.UserId == userId).Select(b => new BookmarkResDto
        //     {
        //         UserId = b.UserId,
        //         LibraryId = b.LibraryId,
        //         Note = b.PersonalNotes,
        //         Library = b.Library.Status == Status.Public && !b.Library.IsDeleted
        //                 ? new LibraryResDto
        //                 {
        //                     Id = b.LibraryId,
        //                     Name = b.Library.Name,
        //                     Platform = b.Library.Platform,
        //                     Category = b.Library.Category,
        //                     Description = b.Library.Description,
        //                     InstallCommand = b.Library.InstallCommand,
        //                     DocUrl = b.Library.DocUrl,
        //                     ImageUrl = b.Library.ImageUrl,
        //                     CreatedAt = b.Library.CreatedAt,
        //                     UpdatedAt = b.Library.UpdatedAt,
        //                     Status = b.Library.Status,
        //                     OwnerId = b.Library.OwnerId,
        //                     OwnerName = b.Library.Owner.Name
        //                 }
        //                 : null
        //     })
        //         .ToListAsync(ct);

        //     return Results.Ok(bookmarks);
        // }).RequireAuthorization();

        group.MapGet("/", async (Db db, ClaimsPrincipal user, CancellationToken ct) =>
        {
            var userId = user.GetExtractedId();

            var res = await db.Bookmarks.Where(b => b.UserId == userId && b.Library.IsDeleted == false && b.Library.Status == Status.Public).Select(b => new BookmarkResDto
            {
                UserId = b.UserId,
                LibraryId = b.LibraryId,
                LibraryName = b.Library.Name,
                Category = b.Library.Category,
                Description = b.Library.Description,
                InstallCommand = b.Library.InstallCommand,
                DocUrl = b.Library.DocUrl,
                ImageUrl = b.Library.ImageUrl,
                CreatedAt = b.Library.CreatedAt,
                UpdatedAt = b.Library.UpdatedAt,
                Status = b.Library.Status,
                OwnerId = b.Library.OwnerId,
                OwnerName = b.Library.Owner.Name,
                Platform = b.Library.Platform,
                Note = b.PersonalNotes

            }).ToListAsync(ct);

            return Results.Ok(res);

        }).RequireAuthorization();



        group.MapPost("/toggle", async (Db db, [FromBody] BookmarkDto bookmark, ClaimsPrincipal user, CancellationToken ct) =>
        {
            var userId = user.GetExtractedId();

            if (bookmark.LibraryId == Guid.Empty)
                return Results.BadRequest(new ErrResDto { Message = "Library id is required." });

            var lib = await db.Libraries.Where(l => l.Id == bookmark.LibraryId).FirstOrDefaultAsync(ct);

            if (lib is null || lib.Status != Status.Public || lib.IsDeleted)
                return Results.BadRequest(new ErrResDto { Message = "Library does not exist or is not public." });

            var userBookmark = await db.Bookmarks.AsTracking().Where(b => b.UserId == userId && b.LibraryId == bookmark.LibraryId).FirstOrDefaultAsync(ct);

            if (userBookmark is null)
            {
                var newBookmark = new Bookmark
                {
                    UserId = userId,
                    LibraryId = bookmark.LibraryId,
                };

                db.Bookmarks.Add(newBookmark);
                await db.SaveChangesAsync(ct);

                return Results.Ok(new { isBookmarked = true });
            }
            else
            {
                db.Bookmarks.Remove(userBookmark);
                await db.SaveChangesAsync(ct);
                return Results.Ok(new { isBookmarked = false });
            }
        }).RequireAuthorization();


        group.MapPut("/set-bookmark", async (Db db, [FromBody] BookmarkDto bookmark, ClaimsPrincipal user, CancellationToken ct) =>
        {
            var userId = user.GetExtractedId();

            if (bookmark.LibraryId == Guid.Empty)
                return Results.BadRequest(new ErrResDto { Message = "Library id is required." });

            var lib = await db.Libraries.Where(l => l.Id == bookmark.LibraryId).FirstOrDefaultAsync(ct);

            if (lib is null || lib.Status != Status.Public || lib.IsDeleted)
                return Results.BadRequest(new ErrResDto { Message = "Library does not exist or is not public." });

            var userBookmark = await db.Bookmarks.AsTracking().Where(b => b.UserId == userId && b.LibraryId == bookmark.LibraryId).FirstOrDefaultAsync(ct);

            if (userBookmark is null)
            {
                db.Bookmarks.Add(new Bookmark
                {
                    UserId = userId,
                    LibraryId = bookmark.LibraryId,
                });

                await db.SaveChangesAsync(ct);
                return Results.Ok(new { isBookmarked = true });
            }

            return Results.Ok(new { isBookmarked = true });
        })
        .RequireAuthorization();


        group.MapPut("/unset-bookmark", async (Db db, [FromBody] BookmarkDto bookmark, ClaimsPrincipal user, CancellationToken ct) =>
        {
            var userId = user.GetExtractedId();

            if (bookmark.LibraryId == Guid.Empty)
                return Results.BadRequest(new ErrResDto { Message = "Library id is required." });

            var userBookmark = await db.Bookmarks.AsTracking().Where(b => b.UserId == userId && b.LibraryId == bookmark.LibraryId).FirstOrDefaultAsync(ct);

            if (userBookmark is not null)
            {
                db.Bookmarks.Remove(userBookmark);
                await db.SaveChangesAsync(ct);
                return Results.Ok(new { isBookmarked = false });
            }

            return Results.Ok(new { isBookmarked = false });
        })
        .RequireAuthorization();




        group.MapPost("/note", async (Db db, [FromBody] BookmarkDto bookmark, ClaimsPrincipal user, CancellationToken ct) =>
        {
            var userId = user.GetExtractedId();

            if (bookmark.LibraryId == Guid.Empty)
                return Results.BadRequest(new ErrResDto { Message = "Library id is required." });

            var userBookmark = await db.Bookmarks.AsTracking().Where(b => b.UserId == userId && b.LibraryId == bookmark.LibraryId).FirstOrDefaultAsync(ct);

            if (userBookmark is null)
            {
                return Results.BadRequest(new ErrResDto { Message = "Bookmark does not exist." });
            }
            else
            {
                userBookmark.PersonalNotes = bookmark.Note;
                await db.SaveChangesAsync(ct);
                return Results.Ok(new { note = bookmark.Note });
            }
        }).RequireAuthorization();
    }
}
