namespace CityCapsule.Models;

/// <summary>
/// A luxury suite for up to four guests, with optional jacuzzi and lounge.
/// Default price: 3 500 kr/night.
/// </summary>
public class Suite : Room
{
    /// <summary>Whether this suite has a jacuzzi.</summary>
    public bool HasJacuzzi { get; set; }

    /// <summary>Whether this suite has a private lounge.</summary>
    public bool HasLounge { get; set; }

    /// <summary>Creates a Suite with optional jacuzzi and lounge.</summary>
    public Suite(string roomNumber, bool hasJacuzzi = true, bool hasLounge = true)
        : base(roomNumber, 3500m)
    {
        RoomType  = "Suite";
        MaxGuests = 4;
        HasJacuzzi = hasJacuzzi;
        HasLounge  = hasLounge;
    }

    /// <inheritdoc/>
    public override void DisplayRoomInfo()
    {
        string status = IsAvailable ? "Available" : "Occupied";
        Console.WriteLine(
            $"  [{RoomNumber}] {RoomType,-12} - {PricePerNight,5} kr/night " +
            $"- Max {MaxGuests} guests " +
            $"- Jacuzzi: {(HasJacuzzi ? "Yes" : "No ")} | Lounge: {(HasLounge ? "Yes" : "No ")}" +
            $"  [{status}]");
    }
}
