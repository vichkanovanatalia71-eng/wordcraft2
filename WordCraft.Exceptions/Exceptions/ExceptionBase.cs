namespace WordCraft.Exceptions.Exceptions;

public class ExceptionBase : Exception
{
    public string Key { get; set; }
    public ExceptionBase(string message) : base(message)
    {
        Key = "";
    }

    protected ExceptionBase(string message, string key) : base(message)
    {
        Key = key;
    }
}
