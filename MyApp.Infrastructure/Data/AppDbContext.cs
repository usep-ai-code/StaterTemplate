using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MyApp.Domain.Entities;
using MyApp.Domain.ValueObjects;
namespace MyApp.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<IdentityUser, IdentityRole, string>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Menu> Menus => Set<Menu>();
    public DbSet<RoleMenu> RoleMenus => Set<RoleMenu>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Menu>(entity =>
        {
            entity.HasKey(menu => menu.Id);
            entity.Property(menu => menu.Name).HasMaxLength(200).IsRequired();
            entity.Property(menu => menu.Url).HasMaxLength(400);
            entity.Property(menu => menu.SortOrder).HasDefaultValue(0);
            entity.Property(menu => menu.IsEnabled).HasDefaultValue(true);
            entity.Property(menu => menu.Permission)
                .HasConversion(
                    permission => permission.Value,
                    value => new MenuPermission(value))
                .HasMaxLength(200)
                .IsRequired();
        });

        builder.Entity<RoleMenu>(entity =>
        {
            entity.HasKey(roleMenu => roleMenu.Id);
            entity.HasIndex(roleMenu => new { roleMenu.RoleId, roleMenu.MenuId }).IsUnique();
        });
    }
}
