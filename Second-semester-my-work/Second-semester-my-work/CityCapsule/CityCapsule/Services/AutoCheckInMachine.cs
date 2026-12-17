namespace CityCapsule.Services;

using CityCapsule.Models;

/// <summary>
/// Simulates the self-service check-in kiosk at City Capsule Hotel.
/// The guest enters their ID, selects a booking, and the machine
/// processes the check-in and "dispenses" a room key card automatically.
/// </summary>
public static class AutoCheckInMachine
{
    /// <summary>
    /// Runs the interactive self-check-in flow.
    /// Called from the main menu when the guest chooses the kiosk option.
    /// </summary>
    public static void Run(Hotel hotel)
    {
        string border = new string('═', 62);
        string thin   = new string('─', 62);

        Console.WriteLine("\n" + border);
        Console.WriteLine("  🏨  CITY CAPSULE — SELF CHECK-IN KIOSK");
        Console.WriteLine(border);
        Console.WriteLine();
        Console.WriteLine("  Welcome! Please enter your Guest ID to begin.");
        Console.Write("  Guest ID: ");

        string? guestId = Console.ReadLine()?.Trim().ToUpper();
        var guest = hotel.FindGuest(guestId ?? "");

        if (guest == null)
        {
            Console.WriteLine();
            Console.WriteLine("  ✗  Guest not found.");
            Console.WriteLine("     Please visit the front desk for assistance.");
            Console.WriteLine(border);
            return;
        }

        Console.WriteLine($"\n  Hello, {guest.Name}! 👋");

        // Find bookings whose check-in date is today or earlier,
        // that have been paid but not yet physically checked in.
        var today = DateTime.Today;
        var readyToCheckIn = guest.ActiveBookings
            .Where(b => b.CheckInDate.Date <= today && b.IsPaid && !b.IsCheckedIn)
            .ToList();

        if (!readyToCheckIn.Any())
        {
            Console.WriteLine();
            Console.WriteLine("  No bookings are ready for check-in today.");

            if (guest.ActiveBookings.Any())
            {
                Console.WriteLine("\n  Your upcoming bookings:");
                Console.WriteLine("  " + thin);
                foreach (var b in guest.ActiveBookings)
                    Console.WriteLine($"    [{b.BookingId}]  Room {b.Room.RoomNumber} ({b.Room.RoomType})  " +
                                      $"Check-in: {b.CheckInDate:dd.MM.yyyy}");
            }
            else
            {
                Console.WriteLine("  You have no active bookings. Please create one from the main menu.");
            }

            Console.WriteLine(border);
            return;
        }

        // Let the guest pick from their ready bookings
        Console.WriteLine("\n  Bookings ready for check-in:");
        Console.WriteLine("  " + thin);

        for (int i = 0; i < readyToCheckIn.Count; i++)
        {
            var b = readyToCheckIn[i];
            Console.WriteLine(
                $"  {i + 1}.  [{b.BookingId}]  Room {b.Room.RoomNumber} ({b.Room.RoomType})  " +
                $"{b.CheckInDate:dd.MM.yyyy} → {b.CheckOutDate:dd.MM.yyyy}  |  " +
                $"{b.CalculateTotalPrice():N0} kr");
        }

        Console.Write("\n  Select booking number: ");

        if (!int.TryParse(Console.ReadLine(), out int choice)
            || choice < 1 || choice > readyToCheckIn.Count)
        {
            Console.WriteLine("  ✗  Invalid selection. Please try again.");
            Console.WriteLine(border);
            return;
        }

        var selected = readyToCheckIn[choice - 1];

        // Simulate kiosk processing
        Console.WriteLine();
        Console.WriteLine("  ⚙️   Processing check-in...");
        System.Threading.Thread.Sleep(600);
        Console.WriteLine("  🔐  Verifying payment ... OK");
        System.Threading.Thread.Sleep(400);
        Console.WriteLine("  🔑  Encoding key card ...");
        System.Threading.Thread.Sleep(600);

        selected.CheckIn();
        
        // AUTO-SAVE: Save after check-in
        CsvService.SaveBookings(hotel.BookingHistory);

        // Print "dispensed" key card
        Console.WriteLine();
        Console.WriteLine("  ┌─── YOUR ROOM KEY CARD " + new string('─', 39) + "┐");
        Console.WriteLine($"  │                                                              │");
        Console.WriteLine($"  │   🏨  City Capsule Hotel                                     │");
        Console.WriteLine($"  │                                                              │");
        Console.WriteLine($"  │   Guest  : {selected.Guest.Name,-50}│");
        Console.WriteLine($"  │   Room   : {selected.Room.RoomNumber,-50}│");
        Console.WriteLine($"  │   Type   : {selected.Room.RoomType,-50}│");
        Console.WriteLine($"  │   Valid  : {selected.CheckInDate:dd.MM.yyyy} → {selected.CheckOutDate:dd.MM.yyyy}{"",32}│");
        Console.WriteLine($"  │                                                              │");
        Console.WriteLine($"  │   ████████████████████   Card dispensed ✓                   │");
        Console.WriteLine("  └" + new string('─', 62) + "┘");
        Console.WriteLine();
        Console.WriteLine("  👇  Please take your key card from the slot below.");
        Console.WriteLine("  🏙️   Enjoy your stay at City Capsule!");
        Console.WriteLine(border + "\n");
    }
}
