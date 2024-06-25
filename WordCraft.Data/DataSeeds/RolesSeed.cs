using Microsoft.EntityFrameworkCore;
using WordCraft.Data.Models.Users;

namespace WordCraft.Data.DataSeeds;

public static class RolesSeed
{
    public static void SeedRoles(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>().HasData(
            new Role { Id = 1, Name = "SuperAdmin", Description = "Has full access"},
            new Role { Id = 2, Name = "Admin", Description = "Has access to admin panel"},
            new Role { Id = 3, Name = "User", Description = "Default user"},
            new Role { Id = 4, Name = "Translator", Description = "Translator"}
        );
    }
}
