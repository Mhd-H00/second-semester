namespace CityCapsule.Models;

/// <summary>
/// A single room for one guest, optionally with a desk.
/// Default price: 800 kr/night.
/// </summary>
public class SingleRoom : Room
{
    /// <summary>Whether this room includes a desk.</summary>
    public bool HasDesk { get; set; }

    /// <summary>Creates a SingleRoom with an optional desk.</summary>
    public SingleRoom(string roomNumber, bool hasDesk = true)
        : base(roomNumber, 800m)
    {
        RoomType  = "SingleRoom";
        MaxGuests = 1;
        HasDesk   = hasDesk;
    }

    /// <inheritdoc/>
    public override void DisplayRoomInfo()
    {
        string status = IsAvailable ? "Available" : "Occupied";
        Console.WriteLine(
            $"  [{RoomNumber}] {RoomType,-12} - {PricePerNight,5} kr/night " +
            $"- Max {MaxGuests} guest  " +
            $"- HasDesk: {(HasDesk ? "Yes" : "No ")}" +
            $"  [{status}]");
    }
}
