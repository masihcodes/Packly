using Microsoft.EntityFrameworkCore;
using Packly.API.src.DB;
using Packly.Models.DTOs.Library;
using Packly.Models.Entities;
using Packly.Models.Enum;

namespace Packly.API.src.Services;



public interface ILibraryService
{
    // Task<PagedResDto<LibraryResDto>> GetPublicLibrariesAsync(LibraryFilterDto filter, CancellationToken ct);
    // Task<PagedResDto<LibraryResDto>> GetOwnedLibrariesAsync(Guid userId, LibraryFilterDto filter, CancellationToken ct);
    // Task<PagedResDto<LibraryResDto>> GetAdminLibrariesAsync(Guid userId, LibraryFilterDto filter, CancellationToken ct);
    // Task<LibraryResDto?> GetLibraryAsync(Guid userId, string role, Guid LibraryId, CancellationToken ct);
    // Task<LibraryResDto?> CreateLibraryAsync(Guid userId, CreateLibraryDto dto, CancellationToken ct);
    // Task<LibraryResDto?> EditLibraryAsync(Guid userId, Guid libraryId, EditLibraryDto dto, CancellationToken ct);
    // Task<LibraryResDto?> DeleteLibraryAsync(Guid userId, Guid libraryId, CancellationToken ct);

    Task<PagedResDto<LibraryResDto>> GetPublicLibrariesAsync(LibraryFilterDto filter, CancellationToken ct);
    Task<PagedResDto<LibraryResDto>> GetOwnedLibrariesAsync(Guid userId, LibraryFilterDto filter, CancellationToken ct);
    Task<PagedResDto<LibraryResDto>> GetAdminLibrariesAsync(LibraryFilterDto filter, CancellationToken ct);


    Task<LibraryResDto?> GetLibraryAsync(Guid userId, Role role, Guid libraryId, CancellationToken ct);


    Task<LibraryResDto?> CreateLibraryAsync(Guid userId, CreateLibraryDto dto, CancellationToken ct);
    Task<LibraryResDto?> EditLibraryAsync(Guid userId, Role role, Guid libraryId, EditLibraryDto dto, CancellationToken ct);


    Task<LibraryResDto?> SetLibraryStatusAsync(Role role, Guid libraryId, Status status, CancellationToken ct);

    Task<LibraryResDto?> SoftDeleteLibraryAsync(Guid userId, Role role, Guid libraryId, CancellationToken ct);
    Task<LibraryResDto?> HardDeleteLibraryAsync(Guid userId, Role role, Guid libraryId, CancellationToken ct);
}



public class LibraryService(Db db) : ILibraryService
{
    public Task<PagedResDto<LibraryResDto>> GetPublicLibrariesAsync(LibraryFilterDto filter, CancellationToken ct)
    {
        var query = db.Libraries.Where(l => !l.IsDeleted && l.Status == Status.Public);

        return ReadPageAsync(query, filter, ct);
    }

    public Task<PagedResDto<LibraryResDto>> GetOwnedLibrariesAsync(Guid userId, LibraryFilterDto filter, CancellationToken ct)
    {
        var query = db.Libraries.Where(l => !l.IsDeleted && l.OwnerId == userId);

        return ReadPageAsync(query, filter, ct);
    }

    public Task<PagedResDto<LibraryResDto>> GetAdminLibrariesAsync(LibraryFilterDto filter, CancellationToken ct)
    {
        IQueryable<Library> query = db.Libraries.Where(l => l.IsDeleted == filter.OnlyDeleted);

        if (filter.Status.HasValue)
            query = query.Where(l => l.Status == filter.Status.Value);

        return ReadPageAsync(query, filter, ct);
    }



    public async Task<LibraryResDto?> GetLibraryAsync(Guid userId, Role role, Guid libraryId, CancellationToken ct)
    {
        var query = db.Libraries.Where(l => l.Id == libraryId);

        if (role != Role.Admin)
            query = query.Where(l => l.OwnerId == userId && !l.IsDeleted);

        return await query.Select(l => new LibraryResDto
        {
            Id = l.Id,
            Name = l.Name,
            Platform = l.Platform,
            Category = l.Category,
            Description = l.Description,
            InstallCommand = l.InstallCommand,
            DocUrl = l.DocUrl,
            ImageUrl = l.ImageUrl,
            Status = l.Status,
            OwnerName = l.Owner.Name,
            OwnerId = l.OwnerId,
            CreatedAt = l.CreatedAt,
            UpdatedAt = l.UpdatedAt,
            IsDeleted = role == Role.Admin ? l.IsDeleted : false,
            DeletedAt = role == Role.Admin ? l.DeletedAt : null
        })
            .FirstOrDefaultAsync(ct);
    }




    public async Task<LibraryResDto?> CreateLibraryAsync(Guid userId, CreateLibraryDto dto, CancellationToken ct)
    {
        var ownerName = await db.Users.Where(u => u.Id == userId && !u.IsDeleted).Select(u => u.Name).SingleOrDefaultAsync(ct);

        if (ownerName is null) return null;

        var newlib = new Library
        {
            Name = dto.Name,
            Platform = dto.Platform,
            Description = dto.Description,
            Category = dto.Category,
            InstallCommand = dto.InstallCommand,
            DocUrl = dto.DocUrl,
            ImageUrl = dto.ImageUrl,
            OwnerId = userId,
        };

        db.Libraries.Add(newlib);
        await db.SaveChangesAsync(ct);


        return new LibraryResDto
        {
            Id = newlib.Id,
            Name = newlib.Name,
            Platform = newlib.Platform,
            Category = newlib.Category,
            Description = newlib.Description,
            InstallCommand = newlib.InstallCommand,
            DocUrl = newlib.DocUrl,
            ImageUrl = newlib.ImageUrl,
            Status = newlib.Status,
            OwnerName = ownerName,
            OwnerId = newlib.OwnerId,
            CreatedAt = newlib.CreatedAt,
            UpdatedAt = newlib.UpdatedAt,
        };
    }

    public async Task<LibraryResDto?> EditLibraryAsync(Guid userId, Role role, Guid libraryId, EditLibraryDto dto, CancellationToken ct)
    {
        var lib = await db.Libraries.AsTracking().Include(l => l.Owner).Where(l => l.Id == libraryId).FirstOrDefaultAsync(ct);

        if (lib == null) return null;
        if ((lib.OwnerId != userId || lib.IsDeleted) && role != Role.Admin) return null;

        if (!string.IsNullOrWhiteSpace(dto.Name))
            lib.Name = dto.Name;
        if (dto.Platform.HasValue)
            lib.Platform = dto.Platform.Value;
        if (!string.IsNullOrWhiteSpace(dto.Category))
            lib.Category = dto.Category;
        if (!string.IsNullOrWhiteSpace(dto.Description))
            lib.Description = dto.Description;
        if (!string.IsNullOrWhiteSpace(dto.InstallCommand))
            lib.InstallCommand = dto.InstallCommand;
        if (!string.IsNullOrWhiteSpace(dto.DocUrl))
            lib.DocUrl = dto.DocUrl;
        if (!string.IsNullOrWhiteSpace(dto.ImageUrl))
            lib.ImageUrl = dto.ImageUrl;

        lib.UpdatedAt = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync(ct);

        return new LibraryResDto
        {
            Id = lib.Id,
            Name = lib.Name,
            Platform = lib.Platform,
            Category = lib.Category,
            Description = lib.Description,
            InstallCommand = lib.InstallCommand,
            DocUrl = lib.DocUrl,
            ImageUrl = lib.ImageUrl,
            Status = lib.Status,
            OwnerName = lib.Owner.Name,
            OwnerId = lib.OwnerId,
            CreatedAt = lib.CreatedAt,
            UpdatedAt = lib.UpdatedAt,
        };
    }




    public async Task<LibraryResDto?> SetLibraryStatusAsync(Role role, Guid libraryId, Status status, CancellationToken ct)
    {
        if (role != Role.Admin) return null;

        var lib = await db.Libraries.AsTracking().Include(l => l.Owner).Where(l => l.Id == libraryId).FirstOrDefaultAsync(ct);

        if (lib == null || lib.IsDeleted) return null;

        if (lib.Status != status)
        {
            lib.Status = status;
            lib.UpdatedAt = DateTimeOffset.UtcNow;
            await db.SaveChangesAsync(ct);
        }
        return new LibraryResDto
        {
            Id = lib.Id,
            Name = lib.Name,
            Platform = lib.Platform,
            Category = lib.Category,
            Description = lib.Description,
            InstallCommand = lib.InstallCommand,
            DocUrl = lib.DocUrl,
            ImageUrl = lib.ImageUrl,
            Status = lib.Status,
            OwnerName = lib.Owner.Name,
            OwnerId = lib.OwnerId,
            CreatedAt = lib.CreatedAt,
            UpdatedAt = lib.UpdatedAt,
        };
    }




    public async Task<LibraryResDto?> SoftDeleteLibraryAsync(Guid userId, Role role, Guid libraryId, CancellationToken ct)
    {
        var lib = await db.Libraries.AsTracking().Include(l => l.Owner).FirstOrDefaultAsync(l => l.Id == libraryId && !l.IsDeleted && (role == Role.Admin || l.OwnerId == userId), ct);

        if (lib is null) return null;

        lib.IsDeleted = true;
        lib.DeletedAt = DateTimeOffset.UtcNow;
        lib.UpdatedAt = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync(ct);

        return new LibraryResDto
        {
            Id = lib.Id,
            Name = lib.Name,
            Platform = lib.Platform,
            Category = lib.Category,
            Description = lib.Description,
            InstallCommand = lib.InstallCommand,
            DocUrl = lib.DocUrl,
            ImageUrl = lib.ImageUrl,
            Status = lib.Status,
            OwnerName = lib.Owner.Name,
            OwnerId = lib.OwnerId,
            CreatedAt = lib.CreatedAt,
            UpdatedAt = lib.UpdatedAt,
        };
    }

    public async Task<LibraryResDto?> HardDeleteLibraryAsync(Guid userId, Role role, Guid libraryId, CancellationToken ct)
    {
        if (role != Role.Admin) return null;

        var lib = await db.Libraries.AsTracking().Include(l => l.Owner).FirstOrDefaultAsync(l => l.Id == libraryId && l.IsDeleted, ct);

        if (lib is null) return null;

        var bookmarks = await db.Bookmarks.Where(b => b.LibraryId == libraryId).ToListAsync(ct);

        db.Bookmarks.RemoveRange(bookmarks);
        db.Libraries.Remove(lib);

        await db.SaveChangesAsync(ct);

        return new LibraryResDto
        {
            Id = lib.Id,
            Name = lib.Name,
            Platform = lib.Platform,
            Category = lib.Category,
            Description = lib.Description,
            InstallCommand = lib.InstallCommand,
            DocUrl = lib.DocUrl,
            ImageUrl = lib.ImageUrl,
            Status = lib.Status,
            OwnerName = lib.Owner.Name,
            OwnerId = lib.OwnerId,
            CreatedAt = lib.CreatedAt,
            UpdatedAt = lib.UpdatedAt,
        };
    }




    private async Task<PagedResDto<LibraryResDto>> ReadPageAsync(IQueryable<Library> query, LibraryFilterDto filter, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var searchPattern = $"%{filter.Search.Trim()}%";
            query = query.Where(l =>
                EF.Functions.ILike(l.Name, searchPattern) || EF.Functions.ILike(l.Description, searchPattern));
        }

        if (filter.Platform.HasValue)
            query = query.Where(l => l.Platform == filter.Platform.Value);

        var totalCount = await query.CountAsync(ct);
        var totalPages = (int)Math.Ceiling(totalCount / (double)filter.PageSize);
        var offset = ((long)filter.Page - 1) * filter.PageSize;

        if (filter.SortBy == SortBy.Name)
            query = query.OrderBy(l => l.Name).ThenBy(l => l.Id);
        else if (filter.SortBy == SortBy.Platform)
            query = query.OrderBy(l => l.Platform).ThenBy(l => l.Id);
        else if (filter.SortBy == SortBy.Category)
            query = query.OrderBy(l => l.Category).ThenBy(l => l.Id);
        else if (filter.SortBy == SortBy.Status)
            query = query.OrderBy(l => l.Status).ThenBy(l => l.Id);
        else if (filter.SortBy == SortBy.CreatedAt)
            query = query.OrderBy(l => l.CreatedAt).ThenBy(l => l.Id);
        else if (filter.SortBy == SortBy.UpdatedAt)
            query = query.OrderBy(l => l.UpdatedAt).ThenBy(l => l.Id);
        else
            query = query.OrderBy(l => l.Id);


        var pagedLibraries = offset >= totalCount
                                            ? []
                                            : await query.Skip((int)offset).Take(filter.PageSize).Select(l => new LibraryResDto
                                            {
                                                Id = l.Id,
                                                Name = l.Name,
                                                Platform = l.Platform,
                                                Category = l.Category,
                                                Description = l.Description,
                                                InstallCommand = l.InstallCommand,
                                                DocUrl = l.DocUrl,
                                                ImageUrl = l.ImageUrl,
                                                Status = l.Status,
                                                OwnerName = l.Owner.Name,
                                                OwnerId = l.OwnerId,
                                                CreatedAt = l.CreatedAt,
                                                UpdatedAt = l.UpdatedAt,
                                                DeletedAt = l.DeletedAt,
                                                IsDeleted = l.IsDeleted
                                            }).ToListAsync(ct);

        return new PagedResDto<LibraryResDto>
        {
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalCount = totalCount,
            TotalPages = totalPages,
            Data = pagedLibraries,
        };
    }

}
