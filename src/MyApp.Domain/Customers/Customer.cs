using MyApp.Domain.Customers.Events;
using MyApp.Domain.Customers.ValueObjects;
using MyApp.SharedKernel.Abstractions;

namespace MyApp.Domain.Customers;

public sealed class Customer : AggregateRoot<Guid>, IAuditableEntity
{
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public Email Email { get; private set; } = Email.Create("unknown@local.dev");
    public PhoneNumber? PhoneNumber { get; private set; }
    public bool IsActive { get; private set; } = true;
    public DateTime CreatedAtUtc { get; private set; }
    public string? CreatedBy { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }
    public string? UpdatedBy { get; private set; }

    public string FullName => $"{FirstName} {LastName}".Trim();

    private Customer() { }

    public static Customer Create(string firstName, string lastName, Email email, PhoneNumber? phone, string? createdBy)
    {
        Customer customer = new Customer
        {
            Id = Guid.NewGuid(),
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            Email = email,
            PhoneNumber = phone,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = createdBy
        };

        customer.RaiseDomainEvent(new CustomerCreatedDomainEvent(customer.Id, customer.FullName, customer.Email.Value));
        return customer;
    }

    public void Update(string firstName, string lastName, Email email, PhoneNumber? phone, string? updatedBy)
    {
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        Email = email;
        PhoneNumber = phone;
        UpdatedAtUtc = DateTime.UtcNow;
        UpdatedBy = updatedBy;
        RaiseDomainEvent(new CustomerUpdatedDomainEvent(Id, FullName));
    }

    public void Deactivate(string? updatedBy)
    {
        IsActive = false;
        UpdatedAtUtc = DateTime.UtcNow;
        UpdatedBy = updatedBy;
        RaiseDomainEvent(new CustomerUpdatedDomainEvent(Id, FullName));
    }

    public void MarkDeleted() =>
        RaiseDomainEvent(new CustomerDeletedDomainEvent(Id, Email.Value));
}
