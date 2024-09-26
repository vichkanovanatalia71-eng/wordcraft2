namespace WordCraft.Firebase.Services;

public class FirebaseService : IFirebaseService
{

    public FirebaseService()
    {
        
    }

    public async Task SendToFirebaseAsync(List<string> tokens, string message)
    {
        Console.WriteLine($"Yeeeey: {message}");
    }
}