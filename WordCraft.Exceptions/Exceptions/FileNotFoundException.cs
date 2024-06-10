namespace WordCraft.Exceptions.Exceptions;

public class FileNotFoundException : ExceptionBase
{
    private const string DefaultMessage = "File not found";
    public FileNotFoundException(): base(DefaultMessage) { }
    public FileNotFoundException(string message, string key = ""): base(message, key) { }
}
