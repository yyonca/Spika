namespace Spika.Application.Common.Exceptions;

// İstek biçim olarak geçerli ama iş kuralı gereği kabul edilemiyor (ör. okul MEB listesinde yok)
public class UnprocessableException : Exception
{
    public UnprocessableException(string message) : base(message)
    {
    }
}
