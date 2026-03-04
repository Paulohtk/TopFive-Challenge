namespace TopFive.Application.Exceptions;

public abstract class ApiException : Exception
{
    protected ApiException(string message, string code) : base(message) => Code = code;
    public string Code { get; }
}

public sealed class BadRequestException : ApiException
{
    public BadRequestException(string message, string code) : base(message, code) { }
}

public sealed class NotFoundException : ApiException
{
    public NotFoundException(string message, string code) : base(message, code) { }
}

public sealed class ConflictException : ApiException
{
    public ConflictException(string message, string code) : base(message, code) { }
}

public sealed class ExternalDependencyException : ApiException
{
    public ExternalDependencyException(string message, string code) : base(message, code) { }
}

public sealed class InternalServerException : ApiException
{
    public InternalServerException(string message, string code) : base(message, code) { }
}