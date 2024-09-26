namespace WordCraft.Firebase.Services;

public interface IFirebaseService
{
    Task SendToFirebaseAsync(List<string> tokens, string message);
}