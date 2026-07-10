namespace MyApp.SharedKernel.Exceptions;

public sealed class ConflictException(string message) : DomainException(message);
