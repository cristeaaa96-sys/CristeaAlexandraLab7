using Microsoft.EntityFrameworkCore;
using ShoppingListAPI.Models;

public class ShoppingListContext(
    DbContextOptions<ShoppingListContext> options)
    : DbContext(options)
{
    public DbSet<ShopList> ShopList { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ShopList>()
            .HasIndex(s => s.Description)
            .IsUnique();
    }
}