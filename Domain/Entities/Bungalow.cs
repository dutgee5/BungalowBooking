using Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities;

public sealed class Bungalow : BaseEntity
{
    private Bungalow() { } // Fore EF Core

    public Bungalow(
        Guid owmerId,
        string title,
        string location,
        decimal nightlyPrice,
        int maxGuests,
        bool hasJacuzzi,
        bool hasFireplace,
        string? description = null)
    {
        if (owmerId == Guid.Empty)
            throw new ArgumentException("Owner ID is mandatory", nameof(owmerId));

        OwnerId = owmerId;

    }


    public Guid OwnerId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Location { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public decimal NightlyPrice { get; private set; }
    public int MaxGuests { get; private set; }
    public bool HasJacuzzi { get; private set; }
    public bool HasFireplace { get; private set; }
    public bool IsPublished { get; private set; }

    public void UpdatePrice(decimal nightlyPrice)
    {
        if (nightlyPrice <= 0)
            throw new ArgumentException("Nightly price must be greater than zero.", nameof(nightlyPrice));

        NightlyPrice = decimal.Round(nightlyPrice, 2);
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void SetCapacity(int maxGuests)
    {
        if (maxGuests <= 0)
            throw new ArgumentException("Maximum guests must be greater than zero.", nameof(maxGuests));

        MaxGuests = maxGuests;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateDetails(string title, string location, bool hasJacuzzi, bool hasFireplace, string? description)
    {
        Title = ValidateTitle(title);
        Location = ValidateLocation(location);
        HasJacuzzi = hasJacuzzi;
        HasFireplace = hasFireplace;
        Description = description;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void SetPublished() { }

    public static string ValidateTitle(string title) =>
        string.IsNullOrWhiteSpace(title)
        ? throw new ArgumentException("Title is mandatory", nameof(title))
        : title.Trim();


    public static string ValidateLocation(string location) =>
        string.IsNullOrWhiteSpace(location)
        ? throw new ArgumentException("Location is mandatory", nameof(location))
        : location.Trim();
}
