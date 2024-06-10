namespace WordCraft.Exceptions.Exceptions;

public class NotFoundException : ExceptionBase
{
    private const string DefaultMessage = "Not found";
    public NotFoundException(): base(DefaultMessage) { }
    public NotFoundException(string message, string key = ""): base(message, key) { }
}
