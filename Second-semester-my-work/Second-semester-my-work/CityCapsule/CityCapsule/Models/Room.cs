namespace CityCapsule.Models;

/// <summary>
/// Abstract base class representing a hotel room.
/// All concrete room types inherit from this class.
/// </summary>
public abstract class Room
{
    // Private backing field for price validation
    private decimal _pricePerNight;

    /// <summary>Unique room identifier, e.g. "101".</summary>
    public string RoomNumber { get; }

    /// <summary>Human-readable room type, set by subclass.</summary>
    public string RoomType { get; protected set; } = "Room";

    /// <summary>
    /// Price per night in NOK. Must be a positive value.
    /// </summary>
    public decimal PricePerNight
    {
        get => _pricePerNight;
        protected set
        {
            if (value <= 0)
                throw new ArgumentException("Price per night must be a positive value.");
            _pricePerNight = value;
        }
    }

    /// <summary>Whether the room is currently available for booking.</summary>
    public bool IsAvailable { get; private set; } = true;

    /// <summary>Maximum number of guests permitted in this room.</summary>
    public int MaxGuests { get; protected set; }

    /// <summary>Initialises common room properties.</summary>
    protected Room(string roomNumber, decimal pricePerNight)
    {
        RoomNumber = roomNumber;
        PricePerNight = pricePerNight;
    }

    /// <summary>Marks the room as occupied (not available).</summary>
    public void SetOccupied() => IsAvailable = false;

    /// <summary>Marks the room as available again.</summary>
    public void SetAvailable() => IsAvailable = true;

    /// <summary>
    /// Displays room-specific information to the console.
    /// Must be implemented by every concrete room subclass.
    /// </summary>
    public abstract void DisplayRoomInfo();
}