using Microsoft.EntityFrameworkCore;
using Packly.API.src.DB;
using Packly.Models.DTOs.Library;
using Packly.Models.Enum;

namespace Packly.API.src.Services;



public interface ILibraryService
{
    Task<PagedResDto<LibraryResDto>> ShowLibrariesAsync(LibraryFilterDto filter, CancellationToken ct);
    Task<PagedResDto<LibraryResDto>> GetLibrariesAsync(Guid userId, LibraryFilterDto filter, CancellationToken ct);
    Task<LibraryResDto?> GetLibraryAsync(Guid userId, Guid LibraryId, CancellationToken ct);
    Task<LibraryResDto?> CreateLibraryAsync(Guid userId, CreateLibraryDto dto, CancellationToken ct);
    Task<LibraryResDto?> EditLibraryAsync(Guid userId, Guid libraryId, EditLibraryDto dto, CancellationToken ct);
    Task<LibraryResDto?> DeleteLibraryAsync(Guid userId, Guid libraryId, CancellationToken ct);

}



public class LibraryService(Db db) : ILibraryService
{

    public async Task<PagedResDto<LibraryResDto>> ShowLibrariesAsync(LibraryFilterDto filter, CancellationToken ct)
    {
        var libraries = db.Libraries.Where(l => !l.IsDeleted && l.Status != Status.Pending).AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var searchPattern = $"%{filter.Search.Trim()}%";

            libraries = libraries.Where(l =>
                EF.Functions.ILike(l.Name, searchPattern) || EF.Functions.ILike(l.Description, searchPattern));
        }

        if (filter.Status.HasValue)
            libraries = libraries.Where(l => l.Status == filter.Status.Value);

        if (filter.Platform.HasValue)
            libraries = libraries.Where(l => l.Platform == filter.Platform.Value);

        var totalCount = await libraries.CountAsync(ct);
        var totalPages = (int)Math.Ceiling(totalCount / (double)filter.PageSize);
        var offset = ((long)filter.Page - 1) * filter.PageSize;

        if (filter.SortBy == SortBy.Name)
            libraries = libraries.OrderBy(l => l.Name).ThenBy(l => l.Id);
        else if (filter.SortBy == SortBy.Platform)
            libraries = libraries.OrderBy(l => l.Platform).ThenBy(l => l.Id);
        else if (filter.SortBy == SortBy.Category)
            libraries = libraries.OrderBy(l => l.Category).ThenBy(l => l.Id);
        else if (filter.SortBy == SortBy.Status)
            libraries = libraries.OrderBy(l => l.Status).ThenBy(l => l.Id);
        else if (filter.SortBy == SortBy.CreatedAt)
            libraries = libraries.OrderBy(l => l.CreatedAt).ThenBy(l => l.Id);
        else if (filter.SortBy == SortBy.UpdatedAt)
            libraries = libraries.OrderBy(l => l.UpdatedAt).ThenBy(l => l.Id);


        var pagedQuery = libraries.Skip((int)offset).Take(filter.PageSize);

        var pagedLibraries = offset >= totalPages ? [] : await pagedQuery.Select(l => new LibraryResDto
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
        })
        .AsSplitQuery()
        .ToListAsync(ct);

        return new PagedResDto<LibraryResDto>
        {
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalCount = totalCount,
            TotalPages = totalPages,
            Data = pagedLibraries,
        };
    }



    public Task<PagedResDto<LibraryResDto>> GetLibrariesAsync(Guid userId, LibraryFilterDto filter, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public async Task<LibraryResDto?> GetLibraryAsync(Guid userId, Role role, Guid LibraryId, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<LibraryResDto?> GetLibraryAsync(Guid userId, Guid LibraryId, CancellationToken ct)
    {
        throw new NotImplementedException();
    }




    public Task<LibraryResDto?> CreateLibraryAsync(Guid userId, CreateLibraryDto dto, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<LibraryResDto?> DeleteLibraryAsync(Guid userId, Guid libraryId, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public Task<LibraryResDto?> EditLibraryAsync(Guid userId, Guid libraryId, EditLibraryDto dto, CancellationToken ct)
    {
        throw new NotImplementedException();
    }


}
