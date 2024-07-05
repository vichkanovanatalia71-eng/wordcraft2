using WordCraft.Data.Models.Users;

namespace WordCraft.Data.Access.Repositories.Users;

/// <summary>
/// Repository for managing user roles.
/// </summary>
public interface IUserRoleRepository
{
    /// <summary>
    /// Assigns a role to a user by adding the provided user role to the database context.
    /// </summary>
    /// <param name="userRole">The user role to be assigned.</param>
    Task AssignRoleToUserAsync(UserRole userRole);

    Task AddUserRolesAsync(List<UserRole> userRoles);
}
