using StreamChat.Clients;

namespace WordCraft.StreamIo;

public interface IStreamChatService
{
    Task<string> CreateToken(string userId);
}

public class StreamChatService : IStreamChatService
{
    private readonly StreamClientFactory _factory;
    private readonly IUserClient _userClient;
    
    public StreamChatService(string apiKey, string apiSecret)
    {
        _factory = new StreamClientFactory(apiKey, apiSecret);
        _userClient = _factory.GetUserClient();
    }
    
    public async Task<string> CreateToken(string userId)
    {
        return _userClient.CreateToken(userId, DateTimeOffset.UtcNow.AddHours(6));
    }
}