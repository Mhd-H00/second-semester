namespace CityCapsule.Models;

/// <summary>
/// A double room for up to two guests, optionally with an extra bed.
/// Default price: 1 200 kr/night.
/// </summary>
public class DoubleRoom : Room
{
    /// <summary>Whether this room has an extra bed.</summary>
    public bool HasExtraBed { get; set; }

    /// <summary>Creates a DoubleRoom with an optional extra bed.</summary>
    public DoubleRoom(string roomNumber, bool hasExtraBed = false)
        : base(roomNumber, 1200m)
    {
        RoomType  = "DoubleRoom";
        MaxGuests = 2;
        HasExtraBed = hasExtraBed;
    }

    /// <inheritdoc/>
    public override void DisplayRoomInfo()
    {
        string status = IsAvailable ? "Available" : "Occupied";
        Console.WriteLine(
            $"  [{RoomNumber}] {RoomType,-12} - {PricePerNight,5} kr/night " +
            $"- Max {MaxGuests} guests " +
            $"- HasExtraBed: {(HasExtraBed ? "Yes" : "No ")}" +
            $"  [{status}]");
    }
}
