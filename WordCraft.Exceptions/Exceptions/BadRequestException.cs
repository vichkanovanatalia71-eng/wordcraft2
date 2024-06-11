namespace WordCraft.Exceptions.Exceptions;

public class BadRequestException : ExceptionBase
{
    private const string DefaultMessage = "Bad request";
    public BadRequestException(): base(DefaultMessage) { }
    public BadRequestException(string message, string key = ""): base(message, key) { }
}
