using WordCraft.Data.Models.Users;

namespace WordCraft.Data.Access.Repositories.Users;

public interface IUserRepository
{
    /// <summary>
    /// Retrieves all users from the data store.
    /// </summary>
    /// <returns>The task result contains an IQueryable object of users.</returns>
    IQueryable<User> GetAllUsers();
    
    /// <summary>
    /// Retrieves all users and all their additional data from the data store.
    /// </summary>
    /// <returns>The task result contains an IQueryable object of users with roles.</returns>
    IQueryable<User> GetAllUsersWithAllDataAsync();

    IQueryable<User> GetAvailableTranslatorsAsync(DateTime orderDate, DateTime endTime, int orderTime, int roleId);
    IQueryable<User> GetAllUsersByRoleAsync(int roleId);

    Task<User?> GetUserWithAllDataByGuidAsync(Guid id);
    
    /// <summary>
    /// Retrieves all users and their roles from the data store.
    /// </summary>
    /// <returns>The task result contains an IQueryable object of users with roles.</returns>
    IQueryable<User> GetAllUsersWithRolesAsync();

    /// <summary>
    /// Retrieves a user by their unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the user.</param>
    /// <returns>The task result contains the user if found, or null.</returns>
    Task<User?> GetUserByIdAsync(int id);
    
    /// <summary>
    /// Retrieves a user by their Guid.
    /// </summary>
    /// <param name="id">The Guid of the user.</param>
    /// <returns>The task result contains the user if found, or null.</returns>
    Task<User?> GetUserByGuidAsync(Guid id);

    /// <summary>
    /// Retrieves a user by their email.
    /// </summary>
    /// <param name="email">The unique email of the user.</param>
    /// <returns>The task result contains the user if found, or null.</returns>
    Task<User?> GetUserByEmailAsync(string email);
    
    /// <summary>
    /// Adds a new user to the data store.
    /// </summary>
    /// <param name="user">The user entity to add.</param>
    Task AddUserAsync(User user);

    Task AddUsersAsync(List<User> user);

    /// <summary>
    /// Updates an existing user in the data store.
    /// </summary>
    /// <param name="user">The user entity with updated information.</param>
    Task UpdateUserAsync(User user);
}