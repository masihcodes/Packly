using Microsoft.EntityFrameworkCore;
using TechVault.Models.Entities;


namespace TechVault.API.src.DB;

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
            model.HasMany(u => u.SelfCreatedLibraries).WithOne(l => l.CreatedBy).HasForeignKey(l => l.CreatorId).OnDelete(DeleteBehavior.Cascade);
            model.HasMany(u => u.Bookmarks).WithOne(b => b.User).HasForeignKey(b => b.UserId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Bookmark>(model =>
        {
            model.HasKey(b => new { b.UserId, b.LibraryId });
            model.HasOne(b => b.User).WithMany(u => u.Bookmarks).HasForeignKey(b => b.UserId).OnDelete(DeleteBehavior.Restrict);
            model.HasOne(b => b.Library).WithMany(l => l.Bookmarks).HasForeignKey(b => b.LibraryId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Library>(model =>
        {
            model.HasKey(l => l.Id);
            model.HasOne(l => l.CreatedBy).WithMany(u => u.SelfCreatedLibraries).HasForeignKey(l => l.CreatorId).OnDelete(DeleteBehavior.Restrict);
            model.HasMany(l => l.Bookmarks).WithOne(b => b.Library).HasForeignKey(b => b.LibraryId).OnDelete(DeleteBehavior.Restrict);
        });

    }
}
