using WordCraft.Data.DbContexts;
using WordCraft.Data.Models.Files;

namespace WordCraft.Data.Access.Repositories.Users;

public class UserFilesRepository : IUserFilesRepository
{
    private readonly WordCraftDbContext _context;
    
    public UserFilesRepository(WordCraftDbContext context)
    {
        _context = context;
    }
    
    public async Task AddUserFileAsync(UserFile userFile)
    {
        _context.Update(userFile);
        await _context.SaveChangesAsync();
    }
}