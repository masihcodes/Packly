using Microsoft.EntityFrameworkCore;
using Packly.Models.Entities;



namespace Packly.API.src.DB;

public class Db(DbContextOptions options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Library> Libraries => Set<Library>();
    public DbSet<Bookmark> Bookmarks => Set<Bookmark>();



    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(model =>
        {
            model.HasKey(u => u.Id);
            model.HasIndex(u => u.Email).IsUnique();
            model.HasMany(u => u.OwnedLibraries).WithOne(l => l.Owner).HasForeignKey(l => l.OwnerId).OnDelete(DeleteBehavior.Restrict);
            model.HasMany(u => u.Bookmarks).WithOne(b => b.User).HasForeignKey(b => b.UserId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Library>(model =>
        {
            model.HasKey(l => l.Id);
            model.HasMany(l => l.Bookmarks).WithOne(b => b.Library).HasForeignKey(b => b.LibraryId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Bookmark>(model =>
        {
            model.HasKey(b => new { b.UserId, b.LibraryId });
        });
    }
}
