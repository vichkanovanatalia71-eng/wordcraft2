namespace WordCraft.Exceptions.Exceptions;

public class UnsupportedMediaTypeException : ExceptionBase
{
    private const string DefaultMessage = "Unsupported media type";
    public UnsupportedMediaTypeException(): base(DefaultMessage) { }
    public UnsupportedMediaTypeException(string message, string key = ""): base(message, key) { }
}
