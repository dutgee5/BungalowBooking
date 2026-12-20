using Domain.Common;
using Domain.Enums;

namespace Domain.Entities;

public sealed class User : BaseEntity
{
    private User() { } // For EF Core 

    public User(string fullName, string email, string passwordHash, UserRole role = UserRole.Guest)
    {
        // todo: application katmanında validation yapılacak. domain katmanında sadece invariant kurallarına bakılacak.
        FullName = ValidateNonEmpty(fullName, nameof(fullName));
        Email = ValidateEmail(email);
        PasswordHash = ValidateNonEmpty(passwordHash, nameof(passwordHash));
        Role = role;
        IsActive = true;
    }

    public string FullName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public UserRole Role { get; private set; }
    public bool IsActive { get; private set; }

    public void UpdateFullName(string fullName)
    {
        FullName = ValidateNonEmpty(fullName, nameof(fullName));
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void PromoteToOwner()
    {
        Role = UserRole.Owner;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Deactivate(string value, string fieldName)
    {
        IsActive = false;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    // Validation methods -> kötü bir yöntem, domain katmanında validation yapılmamalı. application katmanında yapılmalı.
    private static string ValidateNonEmpty(string value, string fieldName)
    {

        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"Cannot deactivate user. {fieldName} is required.", fieldName);
        }

        return value.Trim();
    }


    private static string ValidateEmail(string email)
    {
        var normalized = ValidateNonEmpty(email, nameof(email)).ToLowerInvariant();
        if (!normalized.Contains("@") || !normalized.Contains("."))
        {
            throw new ArgumentException("Enter a valid email address.", nameof(email));
        }
        return normalized;
    }
}
