namespace CityCapsule.Models;

/// <summary>
/// Abstract base class representing a hotel guest.
/// Concrete guest types (Regular, VIP) inherit and override discount logic.
/// </summary>
public abstract class Guest
{
    // Static counter ensures auto-generated IDs are always unique
    private static int _idCounter = 1;
    private string _email = string.Empty;

    /// <summary>Unique auto-generated guest ID, e.g. "G001".</summary>
    public string GuestId { get; }

    /// <summary>Resets the guest ID counter. Use before seeding demo guests.</summary>
    public static void ResetIdCounter() => _idCounter = 1;

    /// <summary>Guest's full name.</summary>
    public string Name { get; set; }

    /// <summary>
    /// Guest's email address.
    /// Validation enforces that the value contains '@'.
    /// </summary>
    public string Email
    {
        get => _email;
        set
        {
            if (!value.Contains('@'))
                throw new ArgumentException("Email address must contain '@'.");
            _email = value;
        }
    }

    /// <summary>All currently active bookings for this guest.</summary>
    public List<Booking> ActiveBookings { get; } = new();

    /// <summary>Maximum number of simultaneous active bookings allowed.</summary>
    public abstract int MaxActiveBookings { get; }

    /// <summary>Initialises base guest properties and assigns an auto-generated ID.</summary>
    protected Guest(string name, string email)
    {
        GuestId = $"G{_idCounter++:D3}";
        Name    = name;
        Email   = email;        // Triggers validation via the property setter
    }

    /// <summary>
    /// Returns the final price after applying any applicable discount.
    /// Concrete subclasses define the discount logic.
    /// </summary>
    public abstract decimal GetDiscount(decimal basePrice);
}
