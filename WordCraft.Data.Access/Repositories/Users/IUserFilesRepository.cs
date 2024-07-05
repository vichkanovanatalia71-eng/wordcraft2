using WordCraft.Data.Models.Files;

namespace WordCraft.Data.Access.Repositories.Users;

public interface IUserFilesRepository
{
    /// <summary>
    /// Adds or updates a user file asynchronously in the database.
    /// </summary>
    /// <param name="userFile">The <see cref="UserFile"/> object to be added or updated.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task AddUserFileAsync(UserFile userFile);
}