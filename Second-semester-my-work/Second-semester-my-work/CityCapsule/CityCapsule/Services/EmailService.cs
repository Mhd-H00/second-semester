namespace CityCapsule.Services;

using CityCapsule.Models;

/// <summary>
/// Simulates sending a booking-confirmation email to the guest.
/// Prints a richly formatted email to the console, including all hotel services.
/// </summary>
public static class EmailService
{
    /// <summary>
    /// "Sends" a booking confirmation for the given booking.
    /// In this simulation the email is printed to the console.
    /// </summary>
    public static void SendBookingConfirmation(Booking booking)
    {
        string border = new string('═', 62);
        string thin   = new string('─', 62);

        Console.WriteLine("\n" + border);
        Console.WriteLine("  📧  BOOKING CONFIRMATION  —  City Capsule Hotel");
        Console.WriteLine(border);
        Console.WriteLine($"  To      : {booking.Guest.Email}");
        Console.WriteLine($"  Subject : Booking {booking.BookingId} Confirmed – City Capsule Hotel");
        Console.WriteLine(thin);
        Console.WriteLine();
        Console.WriteLine($"  Dear {booking.Guest.Name},");
        Console.WriteLine();
        Console.WriteLine("  Thank you for choosing City Capsule Hotel!");
        Console.WriteLine("  Your booking is confirmed. Here are your details:");
        Console.WriteLine();
        Console.WriteLine("  ┌─── Booking Details " + new string('─', 41) + "┐");
        Console.WriteLine($"  │  Booking ID  : {booking.BookingId,-46}│");
        Console.WriteLine($"  │  Room        : {booking.Room.RoomType} — Room {booking.Room.RoomNumber,-36}│");
        Console.WriteLine($"  │  Check-in    : {booking.CheckInDate:dd.MM.yyyy,-46}│");
        Console.WriteLine($"  │  Check-out   : {booking.CheckOutDate:dd.MM.yyyy,-46}│");
        Console.WriteLine($"  │  Nights      : {booking.Nights,-46}│");
        Console.WriteLine($"  │  Total price : {booking.CalculateTotalPrice():N0} kr{new string(' ', 43 - booking.CalculateTotalPrice().ToString("N0").Length)}│");
        Console.WriteLine($"  │  Payment     : {booking.PaymentMethod.GetPaymentInfo(),-46}│");
        Console.WriteLine("  └" + new string('─', 60) + "┘");

        // ── Hotel Services Section ──────────────────────────────────────────
        Console.WriteLine();
        Console.WriteLine("  ─── Everything You Need at City Capsule " + new string('─', 21));
        Console.WriteLine();

        Console.WriteLine("  🍳  BREAKFAST");
        Console.WriteLine("      Served daily  07:00 – 10:00  |  Floor 1 – The Morning Table");
        Console.WriteLine("      Hot buffet · Fresh bread · Eggs · Seasonal fruits · Coffee");
        Console.WriteLine();

        Console.WriteLine("  🍽️   FOOD & DINING");
        Console.WriteLine("      The Capsule Kitchen – open 11:00 – 22:00  |  Floor 1");
        Console.WriteLine("      Healthy wraps, salads and hot meals available all day.");
        Console.WriteLine("      Grab-and-go snack station & 24/7 vending machines.");
        Console.WriteLine();

        Console.WriteLine("  🚲  BICYCLE LOAN  (complimentary for all guests)");
        Console.WriteLine("      Pick up at the Reception desk  |  08:00 – 20:00 daily");
        Console.WriteLine("      City bikes + helmets provided. Explore the city at your own pace!");
        Console.WriteLine();

        Console.WriteLine("  🌆  SKY BAR — TOP OF THE BUILDING  |  Floor 12");
        Console.WriteLine("      City Capsule Sky Lounge");
        Console.WriteLine("      Sun – Thu:  16:00 – 00:00");
        Console.WriteLine("      Fri – Sat:  16:00 – 02:00");
        Console.WriteLine("      Signature cocktails, mocktails & panoramic city views. 🍹");
        Console.WriteLine();

        Console.WriteLine("  🗺️   EXPLORE THE CITY — MAP & LOCAL TIPS");
        Console.WriteLine("      Printed maps + local guides available at Reception.");
        Console.WriteLine("      Highlights within walking distance:");
        Console.WriteLine("        •  City Centre             —   5 min walk");
        Console.WriteLine("        •  Central Station         —   8 min walk");
        Console.WriteLine("        •  Main shopping street    —  10 min walk");
        Console.WriteLine("        •  Waterfront promenade    —  12 min walk");
        Console.WriteLine("        •  City Park               —  15 min walk");
        Console.WriteLine();

        Console.WriteLine("  👕  LAUNDRY ROOM");
        Console.WriteLine("      Self-service laundry  |  Floor B1  |  06:00 – 23:00 daily");
        Console.WriteLine("      Washer: 40 kr  ·  Dryer: 30 kr  (card or coin payment)");
        Console.WriteLine("      Detergent available for purchase at the machine.");
        Console.WriteLine();

        Console.WriteLine("  🧳  LUGGAGE STORAGE");
        Console.WriteLine("      Free storage for checked-in guests  |  Reception desk");
        Console.WriteLine("      Early drop-off & late pick-up available on request.");
        Console.WriteLine("      Secure 24 h lockers: 50 kr/day (card payment).");
        Console.WriteLine();

        Console.WriteLine("  ─── Need Help? " + new string('─', 47));
        Console.WriteLine("  📞  Front Desk (24/7) : +47 000 00 000");
        Console.WriteLine("  📧  Email             : hello@citycapsule.no");
        Console.WriteLine("  🌐  Web               : www.citycapsule.no");
        Console.WriteLine();
        Console.WriteLine("  We look forward to welcoming you!");
        Console.WriteLine("  — The City Capsule Team  🏙️");
        Console.WriteLine();
        Console.WriteLine(border + "\n");
    }
}
