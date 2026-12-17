namespace CityCapsule.Models;

using CityCapsule.Interfaces;

/// <summary>
/// Represents a hotel room booking, linking a Room, a Guest and a payment method.
/// Uses the IPayable interface — never a concrete payment type.
/// </summary>
public class Booking
{
    private static int _idCounter = 1;

    // ── Properties ────────────────────────────────────────────────────────────

    /// <summary>Unique auto-generated booking ID, e.g. "BK001".</summary>
    public string BookingId { get; }

    /// <summary>The room that has been reserved.</summary>
    public Room Room { get; }

    /// <summary>The guest who made the reservation.</summary>
    public Guest Guest { get; }

    /// <summary>Date the guest checks in.</summary>
    public DateTime CheckInDate { get; }

    /// <summary>Date the guest checks out.</summary>
    public DateTime CheckOutDate { get; }

    /// <summary>
    /// Payment method used for this booking.
    /// Stored as the IPayable interface to remain independent of the concrete type.
    /// </summary>
    public IPayable PaymentMethod { get; }

    /// <summary>True once payment has been successfully processed.</summary>
    public bool IsPaid { get; private set; }

    /// <summary>True once the guest has physically checked in.</summary>
    public bool IsCheckedIn { get; private set; }

    /// <summary>Convenience: number of nights between check-in and check-out.</summary>
    public int Nights => (CheckOutDate - CheckInDate).Days;

    // ── Constructor ───────────────────────────────────────────────────────────

    /// <summary>
    /// Creates a new Booking. Validates that check-in precedes check-out.
    /// </summary>
    public Booking(Room room, Guest guest, DateTime checkInDate, DateTime checkOutDate, IPayable paymentMethod)
    {
        if (checkInDate >= checkOutDate)
            throw new ArgumentException("Check-in date must be before check-out date.");

        BookingId     = $"BK{_idCounter++:D3}";
        Room          = room;
        Guest         = guest;
        CheckInDate   = checkInDate;
        CheckOutDate  = checkOutDate;
        PaymentMethod = paymentMethod;
    }

    // ── Methods ───────────────────────────────────────────────────────────────

    /// <summary>
    /// Calculates total price: (nights × price per night), then applies the guest's discount.
    /// </summary>
    public decimal CalculateTotalPrice()
    {
        decimal basePrice = Nights * Room.PricePerNight;
        return Guest.GetDiscount(basePrice);
    }

    /// <summary>
    /// Processes the payment for this booking.
    /// Sets IsPaid to true on success.
    /// </summary>
    public bool ProcessPayment()
    {
        IsPaid = PaymentMethod.ProcessPayment(CalculateTotalPrice());
        return IsPaid;
    }

    /// <summary>
    /// Performs guest check-in: marks the room as occupied.
    /// </summary>
    public void CheckIn()
    {
        Room.SetOccupied();
        IsCheckedIn = true;
        Console.WriteLine($"  ✓ {Guest.Name} has checked in to room {Room.RoomNumber}.");
    }

    /// <summary>
    /// Performs guest check-out: frees the room and logs the event.
    /// </summary>
    public void CheckOut()
    {
        Room.SetAvailable();
        IsCheckedIn = false;
        Console.WriteLine($"  ✓ {Guest.Name} has checked out from room {Room.RoomNumber}.");
        Console.WriteLine($"  📋 Logged: check-out at {DateTime.Now:dd.MM.yyyy HH:mm}");
    }
}