namespace WordCraft.Exceptions.Exceptions;

public class RequestEntityTooLargeException : ExceptionBase
{
    private const string DefaultMessage = "File size is too large";
    public RequestEntityTooLargeException(): base(DefaultMessage) { }
    public RequestEntityTooLargeException(string message, string key = ""): base(message, key) { }
}
