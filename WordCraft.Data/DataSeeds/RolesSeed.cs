using Microsoft.EntityFrameworkCore;
using WordCraft.Constants.Enums;
using WordCraft.Data.Models.Users;

namespace WordCraft.Data.DataSeeds;

public static class RolesSeed
{
    public static void SeedRoles(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>().HasData(
            new Role { Id = 1, Name = Roles.SuperAdmin.ToString(), Description = "Has full access"},
            new Role { Id = 2, Name = Roles.Admin.ToString(), Description = "Has access to admin panel"},
            new Role { Id = 3, Name = Roles.User.ToString(), Description = "Default user"},
            new Role { Id = 4, Name = Roles.Translator.ToString(), Description = "Translator"},
            new Role { Id = 5, Name = Roles.Company.ToString(), Description = "Company"}
        );
    }
}
