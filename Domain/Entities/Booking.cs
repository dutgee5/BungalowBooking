using Domain.Common;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities;

public sealed class Booking : BaseEntity
{
    private Booking() { }

    public Booking(Guid bungalowId, Guid guestId, DateOnly checkIn, DateOnly checkOut, decimal nightlyPrice)
    {
        if (bungalowId == Guid.Empty)
            throw new ArgumentException("Bungalow information is required.", nameof(bungalowId));
        if (guestId == Guid.Empty)
            throw new ArgumentException("Guest information is required.", nameof(guestId));
        if (checkOut <= checkIn)
            throw new ArgumentException("Check-out date must be after check-in date.");
        if (nightlyPrice <= 0)
            throw new ArgumentOutOfRangeException(nameof(nightlyPrice), "Nightly price must be a positive value.");

        BungalowId = bungalowId;
        GuestId = guestId;
        CheckIn = checkIn;
        CheckOut = checkOut;
        var nights = checkOut.DayNumber - checkIn.DayNumber;
        TotalPrice = decimal.Round(nights * nightlyPrice, 2);
        Status = BookingStatus.Pending;
    }

    public Guid BungalowId { get; private set; }
    public Guid GuestId { get; private set; }
    public DateOnly CheckIn { get; private set; }
    public DateOnly CheckOut { get; private set; }
    public decimal TotalPrice { get; private set; }
    public BookingStatus Status { get; private set; }

    public void Confirm()
    {
        if (Status == BookingStatus.Cancelled)
            throw new InvalidOperationException("No confirmation available for cancelled booking.");

        Status = BookingStatus.Confirmed;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status == BookingStatus.Completed)
            throw new InvalidOperationException("No cancellation available for completed booking.");

        Status = BookingStatus.Cancelled;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void MarkCompleted()
    {
        if (Status != BookingStatus.Confirmed)
            throw new InvalidOperationException("Only confirmed bookings can be marked as completed.");

        Status = BookingStatus.Completed;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
