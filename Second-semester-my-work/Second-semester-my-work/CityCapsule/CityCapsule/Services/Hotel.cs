namespace CityCapsule.Services;

using CityCapsule.Interfaces;
using CityCapsule.Models;
using System.Linq;

/// <summary>
/// Central management class for City Capsule Hotel.
/// Handles guests, rooms, and the full booking lifecycle.
/// </summary>
public class Hotel
{
    // ── Properties ────────────────────────────────────────────────────────────

    /// <summary>Hotel name.</summary>
    public string Name { get; }

    /// <summary>All rooms in the hotel (polymorphic list of Room subtypes).</summary>
    public List<Room> Rooms { get; } = new();

    /// <summary>All registered guests (polymorphic list of Guest subtypes).</summary>
    public List<Guest> Guests { get; } = new();

    /// <summary>Complete log of every booking ever created.</summary>
    public List<Booking> BookingHistory { get; } = new();

    // ── Constructor ───────────────────────────────────────────────────────────

    public Hotel(string name)
    {
        Name = name;
    }

    // ── Guest management ──────────────────────────────────────────────────────

    /// <summary>
    /// Registers a new guest. Throws if the email is already in use.
    /// </summary>
    public void RegisterGuest(Guest guest)
    {
        if (Guests.Any(g => g.Email.Equals(guest.Email, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException(
                $"A guest with email '{guest.Email}' is already registered.");

        Guests.Add(guest);
        Console.WriteLine($"  ✓ Guest registered: {guest.Name} — ID: {guest.GuestId}");
        
        // AUTO-SAVE: Save guests list to CSV
        CsvService.SaveGuests(Guests);
    }

    /// <summary>Finds a guest by ID. Returns null if not found.</summary>
    public Guest? FindGuest(string guestId) =>
        Guests.FirstOrDefault(g => g.GuestId.Equals(guestId, StringComparison.OrdinalIgnoreCase));

    // ── Room queries ──────────────────────────────────────────────────────────

    /// <summary>Returns all rooms available for the specified date range (no overlapping bookings).</summary>
    public List<Room> GetAvailableRooms(DateTime checkIn, DateTime checkOut) =>
        Rooms.Where(r => !BookingHistory.Any(b =>
            b.Room.RoomNumber == r.RoomNumber &&
            b.CheckInDate < checkOut &&
            b.CheckOutDate > checkIn)).ToList();

    // ── Booking operations ────────────────────────────────────────────────────

    /// <summary>
    /// Creates, pays for, and logs a new booking.
    /// Validates: guest exists, room exists, room is free, guest under booking limit.
    /// </summary>
    public Booking CreateBooking(
        string guestId, string roomNumber,
        DateTime checkIn, DateTime checkOut,
        IPayable payment)
    {
        var guest = FindGuest(guestId)
            ?? throw new InvalidOperationException($"Guest '{guestId}' not found.");

        var room = Rooms.FirstOrDefault(r =>
            r.RoomNumber.Equals(roomNumber, StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException($"Room '{roomNumber}' not found.");

        if (!room.IsAvailable)
            throw new InvalidOperationException(
                $"Room {roomNumber} is not available for the requested period.");

        if (guest.ActiveBookings.Count >= guest.MaxActiveBookings)
            throw new InvalidOperationException(
                $"{guest.Name} has reached the maximum of {guest.MaxActiveBookings} active bookings.");

        var booking = new Booking(room, guest, checkIn, checkOut, payment);

        if (!booking.ProcessPayment())
            throw new InvalidOperationException("Payment was declined. Booking not created.");

        guest.ActiveBookings.Add(booking);
        BookingHistory.Add(booking);

        if (guest is VipGuest vip)
            vip.AddLoyaltyPoints();

        Console.WriteLine($"\n  ✓ Booking {booking.BookingId} confirmed for {guest.Name}");
        Console.WriteLine($"    {room.RoomType} {room.RoomNumber}  |  " +
                          $"{checkIn:dd.MM.yyyy} → {checkOut:dd.MM.yyyy}  |  {booking.Nights} nights");
        Console.WriteLine($"    Total: {booking.CalculateTotalPrice():N0} kr  |  " +
                          $"Payment: {payment.GetPaymentInfo()}");

        // AUTO-SAVE: Save bookings to CSV immediately after creation
        CsvService.SaveBookings(BookingHistory);

        return booking;
    }

    /// <summary>
    /// Cancels a booking by ID: frees the room and removes it from the guest's active list.
    /// </summary>
    public void CancelBooking(string bookingId)
    {
        var booking = FindBooking(bookingId)
            ?? throw new InvalidOperationException($"Booking '{bookingId}' not found.");

        booking.Room.SetAvailable();
        booking.Guest.ActiveBookings.Remove(booking);

        Console.WriteLine($"  ✓ Booking {bookingId} has been cancelled. " +
                          $"Room {booking.Room.RoomNumber} is now available.");
        
        // AUTO-SAVE: Save updated bookings to CSV
        CsvService.SaveBookings(BookingHistory);
    }

    /// <summary>Prints all active bookings with total prices for the specified guest.</summary>
    public void GetGuestBookings(string guestId)
    {
        var guest = FindGuest(guestId)
            ?? throw new InvalidOperationException($"Guest '{guestId}' not found.");

        if (!guest.ActiveBookings.Any())
        {
            Console.WriteLine($"  {guest.Name} has no active bookings.");
            return;
        }

        Console.WriteLine($"\n  Active bookings for {guest.Name} ({guest.GuestId}):");
        Console.WriteLine("  " + new string('─', 70));

        foreach (var b in guest.ActiveBookings)
        {
            Console.WriteLine(
                $"  [{b.BookingId}]  Room {b.Room.RoomNumber} ({b.Room.RoomType,-12})  " +
                $"{b.CheckInDate:dd.MM.yyyy} → {b.CheckOutDate:dd.MM.yyyy}  " +
                $"{b.Nights} nights  |  {b.CalculateTotalPrice():N0} kr  " +
                $"|  Paid: {(b.IsPaid ? "Yes" : "No")}  " +
                $"|  Checked in: {(b.IsCheckedIn ? "Yes" : "No")}");
        }
    }

    /// <summary>Finds a booking by ID. Returns null if not found.</summary>
    public Booking? FindBooking(string bookingId) =>
        BookingHistory.FirstOrDefault(b =>
            b.BookingId.Equals(bookingId, StringComparison.OrdinalIgnoreCase));
}