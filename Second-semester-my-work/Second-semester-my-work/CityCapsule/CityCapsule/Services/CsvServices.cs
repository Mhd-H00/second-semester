using System.Text;
using CityCapsule.Models;

namespace CityCapsule.Services;

/// <summary>
/// Handles saving and loading hotel data to/from CSV files.
/// </summary>
public static class CsvService
{
    private static readonly string DataFolder = Path.Combine(
        Directory.GetCurrentDirectory(), 
        "Data"
    );
    
    static CsvService()
    {
        // Ensure Data folder exists
        if (!Directory.Exists(DataFolder))
            Directory.CreateDirectory(DataFolder);
    }

    // ── Guests CSV ────────────────────────────────────────────────────────

    /// <summary>Saves all guests to guests.csv</summary>
    public static void SaveGuests(List<Guest> guests)
    {
        var filePath = Path.Combine(DataFolder, "guests.csv");

        using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
        {
            // Header
            writer.WriteLine("GuestId,Name,Email,GuestType,MaxActiveBookings");

            // Data rows
            foreach (var guest in guests)
            {
                var guestType = guest is VipGuest ? "VIP" : "Regular";
                writer.WriteLine($"\"{guest.GuestId}\",\"{guest.Name}\",\"{guest.Email}\",\"{guestType}\",{guest.MaxActiveBookings}");
            }
        }

        Console.WriteLine($"  ✓ Guests saved to {filePath}");
    }

    /// <summary>Loads guests from guests.csv</summary>
    public static List<Guest> LoadGuests()
    {
        var filePath = Path.Combine(DataFolder, "guests.csv");
        var guests = new List<Guest>();

        if (!File.Exists(filePath))
        {
            Console.WriteLine($"  ℹ No guests file found at {filePath}");
            return guests;
        }

        using (var reader = new StreamReader(filePath, Encoding.UTF8))
        {
            string? line;
            bool isFirstLine = true;

            while ((line = reader.ReadLine()) != null)
            {
                if (isFirstLine)
                {
                    isFirstLine = false;
                    continue; // Skip header
                }

                var parts = line.Split(',');
                if (parts.Length < 5) continue;

                parts[0].Trim('"');
                var name = parts[1].Trim('"');
                var email = parts[2].Trim('"');
                var guestType = parts[3].Trim('"');

                Guest guest = guestType == "VIP"
                    ? new VipGuest(name, email)
                    : new RegularGuest(name, email);

                guests.Add(guest);
            }
        }

        Console.WriteLine($"  ✓ Loaded {guests.Count} guests from {filePath}");
        return guests;
    }

    // ── Bookings CSV ──────────────────────────────────────────────────────

    /// <summary>Saves all bookings to bookings.csv</summary>
    public static void SaveBookings(List<Booking> bookings)
    {
        var filePath = Path.Combine(DataFolder, "bookings.csv");

        using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
        {
            // Header
            writer.WriteLine("BookingId,RoomNumber,GuestId,GuestName,CheckInDate,CheckOutDate,IsPaid,IsCheckedIn,TotalPrice");

            // Data rows
            foreach (var booking in bookings)
            {
                writer.WriteLine(
                    $"\"{booking.BookingId}\",\"{booking.Room.RoomNumber}\",\"{booking.Guest.GuestId}\"," +
                    $"\"{booking.Guest.Name}\",\"{booking.CheckInDate:yyyy-MM-dd}\",\"{booking.CheckOutDate:yyyy-MM-dd}\"," +
                    $"{booking.IsPaid},{booking.IsCheckedIn},{booking.CalculateTotalPrice()}");
            }
        }

        Console.WriteLine($"  ✓ Bookings saved to {filePath}");
    }

    /// <summary>Saves booking history to a CSV file for archival/reporting.</summary>
    public static void ExportBookingHistory(List<Booking> bookings)
    {
        var filePath = Path.Combine(DataFolder, "booking_history.csv");

        using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
        {
            writer.WriteLine("BookingId,RoomNumber,RoomType,GuestId,GuestName,CheckInDate,CheckOutDate,Nights,TotalPrice,IsPaid,IsCheckedIn");

            foreach (var booking in bookings)
            {
                writer.WriteLine(
                    $"\"{booking.BookingId}\",\"{booking.Room.RoomNumber}\",\"{booking.Room.RoomType}\"," +
                    $"\"{booking.Guest.GuestId}\",\"{booking.Guest.Name}\",\"{booking.CheckInDate:yyyy-MM-dd}\"," +
                    $"\"{booking.CheckOutDate:yyyy-MM-dd}\",{booking.Nights},{booking.CalculateTotalPrice()}," +
                    $"{booking.IsPaid},{booking.IsCheckedIn}");
            }
        }

        Console.WriteLine($"  ✓ Booking history exported to {filePath}");
    }
}