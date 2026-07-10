namespace MyApp.SharedKernel.Abstractions;

public interface IAuditableEntity
{
    DateTime CreatedAtUtc { get; }
    string? CreatedBy { get; }
    DateTime? UpdatedAtUtc { get; }
    string? UpdatedBy { get; }
}
