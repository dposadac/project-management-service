namespace Kanban.Domain.Exceptions;

public sealed class InvalidCredentialsException : Exception
{
    public const string GenericMessage = "Correo o contrasena incorrectos.";

    public InvalidCredentialsException()
        : base(GenericMessage)
    {
    }

    public InvalidCredentialsException(string message)
        : base(message)
    {
    }

    public InvalidCredentialsException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
